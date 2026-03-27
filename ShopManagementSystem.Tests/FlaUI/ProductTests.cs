using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.UIA3;
using NUnit.Framework;
using System.Threading;

namespace ShopManagementSystem.Tests
{
    [TestFixture]
    public class ProductTests
    {
        private Application _app;
        private UIA3Automation _automation;
        private Window _mainWindow;

        private readonly string _appPath =
          @"C:\Users\taha2\Downloads\Shop-Management-System-19032026-113216am\Shop-Management-System-master-09052022-094213am\ShopManagementSystem\bin\Debug\ShopManagementSystem.exe";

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

        // Helper to open a Product sub-menu
        private void OpenProductMenu(string subMenuName)
        {
            var productMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("PRODUCTS")).AsMenuItem();
            productMenu.Click();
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
        // PRODUCT INSERT TESTS
        // ─────────────────────────────────────────

        // TC-P01: Insert product with all valid fields
        [Test]
        public void TC_P01_InsertProduct_ValidData_ShouldSucceed()
        {
            OpenProductMenu("INSERT");

            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var vendorBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorID")).AsTextBox();
            var amountBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Amount")).AsTextBox();
            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Submit")).AsButton();

            idBox.Text = "401";
            nameBox.Text = "Test Product";
            vendorBox.Text = "200";       // use a valid VendorID from your DB
            amountBox.Text = "500";

            submitBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid product insert");
        }

        // TC-P02: Insert product with empty fields
        [Test]
        public void TC_P02_InsertProduct_EmptyFields_ShouldShowError()
        {
            OpenProductMenu("INSERT");

            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Submit")).AsButton();
            submitBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty fields");
        }

        // TC-P03: Insert product with invalid amount (letters instead of numbers)
        [Test]
        public void TC_P03_InsertProduct_InvalidAmount_ShouldShowError()
        {
            OpenProductMenu("INSERT");

            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var vendorBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorID")).AsTextBox();
            var amountBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Amount")).AsTextBox();
            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Submit")).AsButton();

            idBox.Text = "402";
            nameBox.Text = "Bad Product";
            vendorBox.Text = "201";
            amountBox.Text = "abc";        // invalid amount

            submitBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for invalid amount");
        }

        // TC-P04: Clear button should empty all fields
        [Test]
        public void TC_P04_InsertProduct_ClearButton_ShouldEmptyFields()
        {
            OpenProductMenu("INSERT");

            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductID")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Clear")).AsButton();

            idBox.Text = "999";
            nameBox.Text = "Temp Product";
            Thread.Sleep(300);

            clearBtn.Click();
            Thread.Sleep(500);

            Assert.That(idBox.Text, Is.EqualTo(""),
                "Product ID should be empty after clear");
            Assert.That(nameBox.Text, Is.EqualTo(""),
                "Product Name should be empty after clear");
        }

        // ─────────────────────────────────────────
        // PRODUCT VIEW TESTS
        // ─────────────────────────────────────────

        // TC-P05: View product with valid name should show details
        [Test]
        public void TC_P05_ViewProduct_ValidName_ShouldShowDetails()
        {
            OpenProductMenu("VIEW");

            var searchNameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Search")).AsButton();

            // Use a product name that exists — insert via TC-P01 first
            searchNameBox.Text = "Test Product";
            searchBtn.Click();
            Thread.Sleep(1000);

            // Result fields should be populated
            var prodNameResult = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProdName")).AsTextBox();

            Assert.That(prodNameResult.Text, Is.Not.EqualTo(""),
                "Product details should be displayed for valid product name");
        }

        // TC-P06: View product with invalid name should show error
        [Test]
        public void TC_P06_ViewProduct_InvalidName_ShouldShowError()
        {
            OpenProductMenu("VIEW");

            var searchNameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Search")).AsButton();

            searchNameBox.Text = "NonExistentProduct999";
            searchBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent product");
        }

        // TC-P07: Clear button should reset all view fields
        [Test]
        public void TC_P07_ViewProduct_ClearButton_ShouldResetFields()
        {
            OpenProductMenu("VIEW");

            var searchNameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Clear")).AsButton();

            searchNameBox.Text = "Test Product";
            Thread.Sleep(300);

            clearBtn.Click();
            Thread.Sleep(500);

            Assert.That(searchNameBox.Text, Is.EqualTo(""),
                "Search field should be empty after clear");
        }

        // ─────────────────────────────────────────
        // PRODUCT UPDATE TESTS
        // ─────────────────────────────────────────

        // TC-P08: Update product with valid data should succeed
        [Test]
        public void TC_P08_UpdateProduct_ValidData_ShouldSucceed()
        {
            OpenProductMenu("UPDATE");

            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("productID")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var vendorBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorID")).AsTextBox();
            var amountBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Amount")).AsTextBox();
            var updateBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Update")).AsButton();

            // Use product ID 401 inserted in TC-P01
            idBox.Text = "401";
            nameBox.Text = "Updated Product";
            vendorBox.Text = "200";
            amountBox.Text = "750";

            updateBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid product update");
        }

        // TC-P09: Update product with empty fields should show error
        [Test]
        public void TC_P09_UpdateProduct_EmptyFields_ShouldShowError()
        {
            OpenProductMenu("UPDATE");

            var updateBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Update")).AsButton();
            updateBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty update fields");
        }

        // TC-P10: Clear button should empty all update fields
        [Test]
        public void TC_P10_UpdateProduct_ClearButton_ShouldEmptyFields()
        {
            OpenProductMenu("UPDATE");

            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("productID")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Clear")).AsButton();

            idBox.Text = "401";
            nameBox.Text = "Temp Name";
            Thread.Sleep(300);

            clearBtn.Click();
            Thread.Sleep(500);

            Assert.That(idBox.Text, Is.EqualTo(""),
                "Product ID should be empty after clear");
            Assert.That(nameBox.Text, Is.EqualTo(""),
                "Product Name should be empty after clear");
        }

        // ─────────────────────────────────────────
        // PRODUCT DELETE TESTS
        // ─────────────────────────────────────────

        // TC-P11: Delete product with valid name should succeed
        [Test]
        public void TC_P11_DeleteProduct_ValidName_ShouldSucceed()
        {
            OpenProductMenu("DELETE");

            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Searchbtn")).AsButton();

            // Use "Updated Product" since TC-P08 renamed it
            nameBox.Text = "Updated Product";
            searchBtn.Click();
            Thread.Sleep(1000);

            var deleteBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Deletebtn")).AsButton();
            deleteBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid product delete");
        }

        // TC-P12: Delete product with invalid name should show error
        [Test]
        public void TC_P12_DeleteProduct_InvalidName_ShouldShowError()
        {
            OpenProductMenu("DELETE");

            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("ProductName")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Searchbtn")).AsButton();

            nameBox.Text = "NonExistentProduct999";
            searchBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent product name");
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
