using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.UIA3;
using NUnit.Framework;
using System.Threading;

namespace ShopManagementSystem.Tests
{
    [TestFixture]
    public class StockTests
    {
        private Application _app;
        private UIA3Automation _automation;
        private Window _mainWindow;

        private readonly string _appPath =
             @"C:\Users\taha2\Downloads\Shop-Management-System-19032026-113216am\Shop-Management-System-master-09052022-094213am\ShopManagementSystem\bin\Debug\ShopManagementSystem.exe";

        // Use a ProductID that already exists in your DB
        private const string ValidProductID = "401";

        [SetUp]
        public void Setup()
        {
            _automation = new UIA3Automation();
            _app = Application.Launch(_appPath);
            Thread.Sleep(2000);
            _mainWindow = _app.GetMainWindow(_automation);

            // Login first
            var userBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("userName")).AsTextBox();
            var passBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("password")).AsTextBox();
            var loginBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("loginButton")).AsButton();

            userBox.Text = "admin";
            passBox.Focus();
            Thread.Sleep(200);
            Keyboard.Type("admin");
            loginBtn.Click();
            Thread.Sleep(1500);

            // Dismiss login success dialog
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                ok?.AsButton().Click();
            }

            Thread.Sleep(1000);
            _mainWindow = _app.GetMainWindow(_automation);
        }

        // Helper to open Stock sub-menu
        private void OpenStockMenu(string subMenuName)
        {
            var stockMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("STOCKS")).AsMenuItem();
            stockMenu.Click();
            Thread.Sleep(500);

            var subMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName(subMenuName)).AsMenuItem();
            subMenu.Click();
            Thread.Sleep(1000);
        }

        // Helper to dismiss any OK dialog
        private bool DismissDialog()
        {
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                if (ok != null)
                {
                    ok.AsButton().Click();
                    return true;
                }
            }
            return false;
        }

        // ─────────────────────────────────────────
        // STOCK INSERT TESTS
        // ─────────────────────────────────────────

        // TC-S01: Search by valid ProductID then add stock
        [Test]
        public void TC_S01_InsertStock_ValidProductID_ShouldSucceed()
        {
            OpenStockMenu("INSERT");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();

            productIdBox.Text = ValidProductID;
            searchBtn.Click();
            Thread.Sleep(1000);

            // ProductName should auto-populate after search
            var productNameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();

            Assert.That(productNameBox.Text, Is.Not.EqualTo(""),
                "Product Name should auto-fill after valid ID search");

            // Now set quantity and add
            var quantityBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Quantity")).AsTextBox();
            var addBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Add")).AsButton();

            quantityBox.Text = "50";
            addBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid stock insert");
        }

        // TC-S02: Search with empty ProductID should show error
        [Test]
        public void TC_S02_InsertStock_EmptyProductID_ShouldShowError()
        {
            OpenStockMenu("INSERT");

            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();
            searchBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty Product ID search");
        }

        // TC-S03: Search with invalid ProductID should show error
        [Test]
        public void TC_S03_InsertStock_InvalidProductID_ShouldShowError()
        {
            OpenStockMenu("INSERT");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();

            productIdBox.Text = "99999";   // non-existent ID
            searchBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for invalid Product ID");
        }

        // TC-S04: Add stock with empty quantity should show error
        [Test]
        public void TC_S04_InsertStock_EmptyQuantity_ShouldShowError()
        {
            OpenStockMenu("INSERT");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();

            productIdBox.Text = ValidProductID;
            searchBtn.Click();
            Thread.Sleep(1000);

            // Leave quantity empty and click Add
            var addBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Add")).AsButton();
            addBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty quantity");
        }

        // TC-S05: Clear button should reset insert form
        [Test]
        public void TC_S05_InsertStock_ClearButton_ShouldResetFields()
        {
            OpenStockMenu("INSERT");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var quantityBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Quantity")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("clear")).AsButton();

            productIdBox.Text = ValidProductID;
            quantityBox.Text = "10";
            Thread.Sleep(300);

            clearBtn.Click();
            Thread.Sleep(500);

            Assert.That(productIdBox.Text, Is.EqualTo(""),
                "Product ID should be empty after clear");
            Assert.That(quantityBox.Text, Is.EqualTo(""),
                "Quantity should be empty after clear");
        }

        // ─────────────────────────────────────────
        // STOCK VIEW TESTS
        // ─────────────────────────────────────────

        // TC-S06: View stock with valid ProductID should show details
        [Test]
        public void TC_S06_ViewStock_ValidProductID_ShouldShowDetails()
        {
            OpenStockMenu("VIEW");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();

            productIdBox.Text = ValidProductID;
            searchBtn.Click();
            Thread.Sleep(1000);

            // Quantity and ProductName should be populated
            var quantityBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Quantity")).AsTextBox();
            var productNameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Productname")).AsTextBox();

            Assert.That(quantityBox.Text, Is.Not.EqualTo(""),
                "Quantity should be displayed for valid Product ID");
            Assert.That(productNameBox.Text, Is.Not.EqualTo(""),
                "Product Name should be displayed for valid Product ID");
        }

        // TC-S07: View stock with invalid ProductID should show error
        [Test]
        public void TC_S07_ViewStock_InvalidProductID_ShouldShowError()
        {
            OpenStockMenu("VIEW");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();

            productIdBox.Text = "99999";
            searchBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent Product ID");
        }

        // TC-S08: Clear button should reset view fields
        [Test]
        public void TC_S08_ViewStock_ClearButton_ShouldResetFields()
        {
            OpenStockMenu("VIEW");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("clear")).AsButton();

            productIdBox.Text = ValidProductID;
            Thread.Sleep(300);

            clearBtn.Click();
            Thread.Sleep(500);

            Assert.That(productIdBox.Text, Is.EqualTo(""),
                "Product ID should be empty after clear");
        }

        // ─────────────────────────────────────────
        // STOCK UPDATE TESTS
        // ─────────────────────────────────────────

        // TC-S09: Update stock with valid ProductID should succeed
        [Test]
        public void TC_S09_UpdateStock_ValidProductID_ShouldSucceed()
        {
            OpenStockMenu("UPDATE");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();

            productIdBox.Text = ValidProductID;
            searchBtn.Click();
            Thread.Sleep(1000);

            // ProductName should auto-populate
            var productNameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();

            Assert.That(productNameBox.Text, Is.Not.EqualTo(""),
                "Product Name should auto-fill after valid ID search");

            // Update quantity
            var quantityBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Quantity")).AsTextBox();
            var updateBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("update")).AsButton();

            quantityBox.Text = "100";
            updateBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid stock update");
        }

        // TC-S10: Update stock with invalid ProductID should show error
        [Test]
        public void TC_S10_UpdateStock_InvalidProductID_ShouldShowError()
        {
            OpenStockMenu("UPDATE");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();

            productIdBox.Text = "99999";
            searchBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent Product ID");
        }

        // TC-S11: Update stock with empty quantity should show error
        [Test]
        public void TC_S11_UpdateStock_EmptyQuantity_ShouldShowError()
        {
            OpenStockMenu("UPDATE");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("search")).AsButton();

            productIdBox.Text = ValidProductID;
            searchBtn.Click();
            Thread.Sleep(1000);

            // Clear quantity then update
            var quantityBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Quantity")).AsTextBox();
            var updateBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("update")).AsButton();

            quantityBox.Text = "";
            updateBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty quantity on update");
        }

        // TC-S12: Clear button should reset update form
        [Test]
        public void TC_S12_UpdateStock_ClearButton_ShouldResetFields()
        {
            OpenStockMenu("UPDATE");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var quantityBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Quantity")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("clear")).AsButton();

            productIdBox.Text = ValidProductID;
            quantityBox.Text = "50";
            Thread.Sleep(300);

            clearBtn.Click();
            Thread.Sleep(500);

            Assert.That(productIdBox.Text, Is.EqualTo(""),
                "Product ID should be empty after clear");
            Assert.That(quantityBox.Text, Is.EqualTo(""),
                "Quantity should be empty after clear");
        }

        // ─────────────────────────────────────────
        // STOCK DELETE TESTS
        // ─────────────────────────────────────────

        // TC-S13: Delete stock with valid ProductID should succeed
        [Test]
        public void TC_S13_DeleteStock_ValidProductID_ShouldSucceed()
        {
            OpenStockMenu("DELETE");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Search")).AsButton();

            productIdBox.Text = ValidProductID;
            searchBtn.Click();
            Thread.Sleep(1000);

            var deleteBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Delete")).AsButton();
            deleteBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid stock delete");
        }

        // TC-S14: Delete stock with invalid ProductID should show error
        [Test]
        public void TC_S14_DeleteStock_InvalidProductID_ShouldShowError()
        {
            OpenStockMenu("DELETE");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Search")).AsButton();

            productIdBox.Text = "99999";
            searchBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent Product ID");
        }

        // TC-S15: Clear button should reset delete form
        [Test]
        public void TC_S15_DeleteStock_ClearButton_ShouldResetFields()
        {
            OpenStockMenu("DELETE");

            var productIdBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Clear")).AsButton();

            productIdBox.Text = ValidProductID;
            Thread.Sleep(300);

            clearBtn.Click();
            Thread.Sleep(500);

            Assert.That(productIdBox.Text, Is.EqualTo(""),
                "Product ID should be empty after clear");
        }

        [TearDown]
        public void TearDown()
        {
            Thread.Sleep(500);
            _app?.Close();
            _automation?.Dispose();
        }
    }
}