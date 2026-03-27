using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using System.Threading;

namespace ShopTests.WinAppDriver
{
    [TestFixture]
    public class StockTests
    {
        private WindowsDriver<WindowsElement>? _driver;
        private WindowsDriver<WindowsElement>? _session;

        private readonly string _appPath =
            @"C:\Users\taha2\Downloads\Shop-Management-System-19032026-113216am\Shop-Management-System-master-09052022-094213am\ShopManagementSystem\bin\Debug\ShopManagementSystem.exe";

        private const string ValidProductID = "333";

        [SetUp]
        public void Setup()
        {
            var options = new AppiumOptions();
            options.AddAdditionalCapability("app", _appPath);
            options.AddAdditionalCapability("deviceName", "WindowsPC");
            options.AddAdditionalCapability("platformName", "Windows");

            _driver = new WindowsDriver<WindowsElement>(
                new Uri("http://127.0.0.1:4723"), options);

            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            Thread.Sleep(2000);

            // Login first
            _driver.FindElementByAccessibilityId("userName").SendKeys("admin");
            _driver.FindElementByAccessibilityId("password").SendKeys("admin");
            _driver.FindElementByAccessibilityId("loginButton").Click();
            Thread.Sleep(1500);

            try { _driver.FindElementByName("OK").Click(); } catch { }
            Thread.Sleep(1000);

            // Attach to desktop for child windows
            var desktopOptions = new AppiumOptions();
            desktopOptions.AddAdditionalCapability("app", "Root");
            desktopOptions.AddAdditionalCapability("deviceName", "WindowsPC");
            desktopOptions.AddAdditionalCapability("platformName", "Windows");
            _session = new WindowsDriver<WindowsElement>(
                new Uri("http://127.0.0.1:4723"), desktopOptions);
            Thread.Sleep(1000);
        }

        private void OpenStockMenu(string subMenuName)
        {
            // Find the main application window
            var mainWindow = _session!.FindElementByName("FormMenu");

            // Find the menu strip inside the main window
            var menuStrip = mainWindow.FindElementByAccessibilityId("menuStrip");

            // Click the STOCKS menu
            var stockMenu = menuStrip.FindElementByName("STOCKS");
            stockMenu.Click();
            Thread.Sleep(500);

            // Click the submenu (INSERT, DELETE, VIEW, UPDATE)
            var subMenu = mainWindow.FindElementByName(subMenuName);
            subMenu.Click();
            Thread.Sleep(1000);
        }

        private bool DismissDialog()
        {
            try
            {
                var ok = _session!.FindElementByName("OK");
                ok.Click();
                return true;
            }
            catch { return false; }
        }

        // ─────────────────────────────────────────
        // STOCK INSERT TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_S01_InsertStock_ValidProductID_ShouldSucceed()
        {
            OpenStockMenu("INSERT");
            var stockInsertWindow = _session!.FindElementByName("StockInsert");

            stockInsertWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            stockInsertWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            var productNameBox = stockInsertWindow.FindElementByAccessibilityId("ProductName");
            string nameText = productNameBox.GetAttribute("Value.Value") ?? productNameBox.Text ?? "";
            Assert.That(nameText.Trim(), Is.Not.EqualTo(""),
                "Product Name should auto-fill after valid ID search");

            stockInsertWindow.FindElementByAccessibilityId("Quantity").SendKeys("50");
            stockInsertWindow.FindElementByAccessibilityId("Add").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid stock insert");
        }

        [Test]
        public void TC_S02_InsertStock_EmptyProductID_ShouldShowError()
        {
            OpenStockMenu("INSERT");
            var stockInsertWindow = _session!.FindElementByName("StockInsert");

            stockInsertWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty Product ID");
        }

        [Test]
        public void TC_S03_InsertStock_InvalidProductID_ShouldShowError()
        {
            OpenStockMenu("INSERT");
            var stockInsertWindow = _session!.FindElementByName("StockInsert");

            stockInsertWindow.FindElementByAccessibilityId("ProductID").SendKeys("99999");
            stockInsertWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for invalid Product ID");
        }

        [Test]
        public void TC_S04_InsertStock_EmptyQuantity_ShouldShowError()
        {
            OpenStockMenu("INSERT");
            var stockInsertWindow = _session!.FindElementByName("StockInsert");

            stockInsertWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            stockInsertWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            stockInsertWindow.FindElementByAccessibilityId("Add").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty quantity");
        }

        [Test]
        public void TC_S05_InsertStock_ClearButton_ShouldResetFields()
        {
            OpenStockMenu("INSERT");
            var stockInsertWindow = _session!.FindElementByName("StockInsert");

            stockInsertWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            stockInsertWindow.FindElementByAccessibilityId("Quantity").SendKeys("10");
            Thread.Sleep(300);

            stockInsertWindow.FindElementByAccessibilityId("clear").Click();
            Thread.Sleep(500);

            var idBox = stockInsertWindow.FindElementByAccessibilityId("ProductID");
            var qtyBox = stockInsertWindow.FindElementByAccessibilityId("Quantity");

            string idText = idBox.GetAttribute("Value.Value") ?? idBox.Text ?? "";
            string qtyText = qtyBox.GetAttribute("Value.Value") ?? qtyBox.Text ?? "";

            Assert.That(idText.Trim(), Is.EqualTo(""),
                $"Product ID should be empty after clear but was '{idText}'");
            Assert.That(qtyText.Trim(), Is.EqualTo(""),
                $"Quantity should be empty after clear but was '{qtyText}'");
        }

        // ─────────────────────────────────────────
        // STOCK VIEW TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_S06_ViewStock_ValidProductID_ShouldShowDetails()
        {
            OpenStockMenu("VIEW");
            var stockViewWindow = _session!.FindElementByName("StockView");

            stockViewWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            stockViewWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            var qtyBox = stockViewWindow.FindElementByAccessibilityId("Quantity");
            var nameBox = stockViewWindow.FindElementByAccessibilityId("Productname");

            string qtyText = qtyBox.GetAttribute("Value.Value") ?? qtyBox.Text ?? "";
            string nameText = nameBox.GetAttribute("Value.Value") ?? nameBox.Text ?? "";

            Assert.That(qtyText.Trim(), Is.Not.EqualTo(""),
                "Quantity should be displayed for valid Product ID");
            Assert.That(nameText.Trim(), Is.Not.EqualTo(""),
                "Product Name should be displayed for valid Product ID");
        }

        [Test]
        public void TC_S07_ViewStock_InvalidProductID_ShouldShowError()
        {
            OpenStockMenu("VIEW");
            var stockViewWindow = _session!.FindElementByName("StockView");

            stockViewWindow.FindElementByAccessibilityId("ProductID").SendKeys("99999");
            stockViewWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent Product ID");
        }

        [Test]
        public void TC_S08_ViewStock_ClearButton_ShouldResetFields()
        {
            OpenStockMenu("VIEW");
            var stockViewWindow = _session!.FindElementByName("StockView");

            stockViewWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            Thread.Sleep(300);

            stockViewWindow.FindElementByAccessibilityId("clear").Click();
            Thread.Sleep(500);

            var idBox = stockViewWindow.FindElementByAccessibilityId("ProductID");
            string idText = idBox.GetAttribute("Value.Value") ?? idBox.Text ?? "";

            Assert.That(idText.Trim(), Is.EqualTo(""),
                "Product ID should be empty after clear");
        }

        // ─────────────────────────────────────────
        // STOCK UPDATE TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_S09_UpdateStock_ValidProductID_ShouldSucceed()
        {
            OpenStockMenu("UPDATE");
            var stockUpdateWindow = _session!.FindElementByName("StockUpdate");

            stockUpdateWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            stockUpdateWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            var productNameBox = stockUpdateWindow.FindElementByAccessibilityId("ProductName");
            string nameText = productNameBox.GetAttribute("Value.Value") ?? productNameBox.Text ?? "";
            Assert.That(nameText.Trim(), Is.Not.EqualTo(""),
                "Product Name should auto-fill after valid ID search");

            stockUpdateWindow.FindElementByAccessibilityId("Quantity").SendKeys("100");
            stockUpdateWindow.FindElementByAccessibilityId("update").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid stock update");
        }

        [Test]
        public void TC_S10_UpdateStock_InvalidProductID_ShouldShowError()
        {
            OpenStockMenu("UPDATE");
            var stockUpdateWindow = _session!.FindElementByName("StockUpdate");

            stockUpdateWindow.FindElementByAccessibilityId("ProductID").SendKeys("99999");
            stockUpdateWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent Product ID");
        }

        [Test]
        public void TC_S11_UpdateStock_EmptyQuantity_ShouldShowError()
        {
            OpenStockMenu("UPDATE");
            var stockUpdateWindow = _session!.FindElementByName("StockUpdate");

            stockUpdateWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            stockUpdateWindow.FindElementByAccessibilityId("search").Click();
            Thread.Sleep(1000);

            stockUpdateWindow.FindElementByAccessibilityId("Quantity").Clear();
            stockUpdateWindow.FindElementByAccessibilityId("update").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty quantity on update");
        }

        [Test]
        public void TC_S12_UpdateStock_ClearButton_ShouldResetFields()
        {
            OpenStockMenu("UPDATE");
            var stockUpdateWindow = _session!.FindElementByName("StockUpdate");

            stockUpdateWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            stockUpdateWindow.FindElementByAccessibilityId("Quantity").SendKeys("50");
            Thread.Sleep(300);

            stockUpdateWindow.FindElementByAccessibilityId("clear").Click();
            Thread.Sleep(500);

            var idBox = stockUpdateWindow.FindElementByAccessibilityId("ProductID");
            var qtyBox = stockUpdateWindow.FindElementByAccessibilityId("Quantity");

            string idText = idBox.GetAttribute("Value.Value") ?? idBox.Text ?? "";
            string qtyText = qtyBox.GetAttribute("Value.Value") ?? qtyBox.Text ?? "";

            Assert.That(idText.Trim(), Is.EqualTo(""),
                $"Product ID should be empty after clear but was '{idText}'");
            Assert.That(qtyText.Trim(), Is.EqualTo(""),
                $"Quantity should be empty after clear but was '{qtyText}'");
        }

        // ─────────────────────────────────────────
        // STOCK DELETE TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_S13_DeleteStock_ValidProductID_ShouldSucceed()
        {
            OpenStockMenu("DELETE");
            var stockDeleteWindow = _session!.FindElementByName("StockDelete");

            stockDeleteWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            stockDeleteWindow.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1000);

            stockDeleteWindow.FindElementByAccessibilityId("Delete").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid stock delete");
        }

        [Test]
        public void TC_S14_DeleteStock_InvalidProductID_ShouldShowError()
        {
            OpenStockMenu("DELETE");
            var stockDeleteWindow = _session!.FindElementByName("StockDelete");

            stockDeleteWindow.FindElementByAccessibilityId("ProductID").SendKeys("99999");
            stockDeleteWindow.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent Product ID");
        }

        [Test]
        public void TC_S15_DeleteStock_ClearButton_ShouldResetFields()
        {
            OpenStockMenu("DELETE");
            var stockDeleteWindow = _session!.FindElementByName("StockDelete");

            stockDeleteWindow.FindElementByAccessibilityId("ProductID").SendKeys(ValidProductID);
            Thread.Sleep(300);

            stockDeleteWindow.FindElementByAccessibilityId("Clear").Click();
            Thread.Sleep(500);

            var idBox = stockDeleteWindow.FindElementByAccessibilityId("ProductID");
            string idText = idBox.GetAttribute("Value.Value") ?? idBox.Text ?? "";

            Assert.That(idText.Trim(), Is.EqualTo(""),
                "Product ID should be empty after clear");
        }

        [TearDown]
        public void TearDown()
        {
            Thread.Sleep(500);
            if (_session != null)
            {
                _session.Quit();
                _session.Dispose();
                _session = null!;
            }
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null!;
            }
        }
    }
}