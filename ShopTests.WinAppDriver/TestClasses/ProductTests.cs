using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using System.Threading;

namespace ShopTests.WinAppDriver
{
    [TestFixture]
    public class ProductTests
    {
        private WindowsDriver<WindowsElement>? _driver;
        private WindowsDriver<WindowsElement>? _session;

        private readonly string _appPath =
            @"C:\Users\taha2\Downloads\Shop-Management-System-19032026-113216am\Shop-Management-System-master-09052022-094213am\ShopManagementSystem\bin\Debug\ShopManagementSystem.exe";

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

        private void OpenProductMenu(string subMenuName)
        {
            // Find the main application window by its title (FormMenu)
            var mainWindow = _session!.FindElementByName("FormMenu");

            // Find the menu strip inside the main window
            var menuStrip = mainWindow.FindElementByAccessibilityId("menuStrip");

            // Click the PRODUCTS menu
            var productMenu = menuStrip.FindElementByName("PRODUCTS");
            productMenu.Click();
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
        // PRODUCT INSERT TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_P01_InsertProduct_ValidData_ShouldSucceed()
        {
            OpenProductMenu("INSERT");
            var productInsertWindow = _session!.FindElementByName("ProductInsert");

            productInsertWindow.FindElementByAccessibilityId("ProductID").SendKeys("401");
            productInsertWindow.FindElementByAccessibilityId("ProductName").SendKeys("Test Product");
            productInsertWindow.FindElementByAccessibilityId("VendorID").SendKeys("200");
            productInsertWindow.FindElementByAccessibilityId("Amount").SendKeys("500");
            productInsertWindow.FindElementByAccessibilityId("Submit").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid product insert");
        }

        [Test]
        public void TC_P02_InsertProduct_EmptyFields_ShouldShowError()
        {
            OpenProductMenu("INSERT");
            var productInsertWindow = _session!.FindElementByName("ProductInsert");

            productInsertWindow.FindElementByAccessibilityId("Submit").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty fields");
        }

        [Test]
        public void TC_P03_InsertProduct_InvalidAmount_ShouldShowError()
        {
            OpenProductMenu("INSERT");
            var productInsertWindow = _session!.FindElementByName("ProductInsert");

            productInsertWindow.FindElementByAccessibilityId("ProductID").SendKeys("402");
            productInsertWindow.FindElementByAccessibilityId("ProductName").SendKeys("Bad Product");
            productInsertWindow.FindElementByAccessibilityId("VendorID").SendKeys("201");
            productInsertWindow.FindElementByAccessibilityId("Amount").SendKeys("abc");
            productInsertWindow.FindElementByAccessibilityId("Submit").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for invalid amount");
        }

        [Test]
        public void TC_P04_InsertProduct_ClearButton_ShouldEmptyFields()
        {
            OpenProductMenu("INSERT");
            var productInsertWindow = _session!.FindElementByName("ProductInsert");

            productInsertWindow.FindElementByAccessibilityId("ProductID").SendKeys("999");
            productInsertWindow.FindElementByAccessibilityId("ProductName").SendKeys("Temp Product");
            Thread.Sleep(300);

            productInsertWindow.FindElementByAccessibilityId("Clear").Click();
            Thread.Sleep(500);

            var idBox = productInsertWindow.FindElementByAccessibilityId("ProductID");
            var nameBox = productInsertWindow.FindElementByAccessibilityId("ProductName");

            string idText = idBox.GetAttribute("Value.Value") ?? idBox.Text ?? "";
            string nameText = nameBox.GetAttribute("Value.Value") ?? nameBox.Text ?? "";

            Assert.That(idText.Trim(), Is.EqualTo(""),
                $"Product ID should be empty after clear but was '{idText}'");
            Assert.That(nameText.Trim(), Is.EqualTo(""),
                $"Product Name should be empty after clear but was '{nameText}'");
        }

        // ─────────────────────────────────────────
        // PRODUCT VIEW TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_P05_ViewProduct_ValidName_ShouldShowDetails()
        {
            OpenProductMenu("VIEW");
            var productViewWindow = _session!.FindElementByName("ProductView");

            productViewWindow.FindElementByAccessibilityId("ProductName").SendKeys("Test Product");
            productViewWindow.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1000);

            var prodNameResult = productViewWindow.FindElementByAccessibilityId("ProdName");
            string resultText = prodNameResult.GetAttribute("Value.Value") ?? prodNameResult.Text ?? "";

            Assert.That(resultText.Trim(), Is.Not.EqualTo(""),
                "Product details should be displayed for valid product name");
        }

        [Test]
        public void TC_P06_ViewProduct_InvalidName_ShouldShowError()
        {
            OpenProductMenu("VIEW");
            var productViewWindow = _session!.FindElementByName("ProductView");

            productViewWindow.FindElementByAccessibilityId("ProductName").SendKeys("NonExistentProduct999");
            productViewWindow.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent product");
        }

        [Test]
        public void TC_P07_ViewProduct_ClearButton_ShouldResetFields()
        {
            OpenProductMenu("VIEW");
            var productViewWindow = _session!.FindElementByName("ProductView");

            productViewWindow.FindElementByAccessibilityId("ProductName").SendKeys("Test Product");
            Thread.Sleep(300);

            productViewWindow.FindElementByAccessibilityId("Clear").Click();
            Thread.Sleep(500);

            var nameBox = productViewWindow.FindElementByAccessibilityId("ProductName");
            string nameText = nameBox.GetAttribute("Value.Value") ?? nameBox.Text ?? "";

            Assert.That(nameText.Trim(), Is.EqualTo(""),
                "Search field should be empty after clear");
        }

        // ─────────────────────────────────────────
        // PRODUCT UPDATE TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_P08_UpdateProduct_ValidData_ShouldSucceed()
        {
            OpenProductMenu("UPDATE");
            var productUpdateWindow = _session!.FindElementByName("ProductUpdate");

            productUpdateWindow.FindElementByAccessibilityId("productID").SendKeys("401");
            productUpdateWindow.FindElementByAccessibilityId("ProductName").SendKeys("Updated Product");
            productUpdateWindow.FindElementByAccessibilityId("VendorID").SendKeys("200");
            productUpdateWindow.FindElementByAccessibilityId("Amount").SendKeys("750");
            productUpdateWindow.FindElementByAccessibilityId("Update").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid product update");
        }

        [Test]
        public void TC_P09_UpdateProduct_EmptyFields_ShouldShowError()
        {
            OpenProductMenu("UPDATE");
            var productUpdateWindow = _session!.FindElementByName("ProductUpdate");

            productUpdateWindow.FindElementByAccessibilityId("Update").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty update fields");
        }

        [Test]
        public void TC_P10_UpdateProduct_ClearButton_ShouldEmptyFields()
        {
            OpenProductMenu("UPDATE");
            var productUpdateWindow = _session!.FindElementByName("ProductUpdate");

            productUpdateWindow.FindElementByAccessibilityId("productID").SendKeys("401");
            productUpdateWindow.FindElementByAccessibilityId("ProductName").SendKeys("Temp Name");
            Thread.Sleep(300);

            productUpdateWindow.FindElementByAccessibilityId("Clear").Click();
            Thread.Sleep(500);

            var idBox = productUpdateWindow.FindElementByAccessibilityId("productID");
            var nameBox = productUpdateWindow.FindElementByAccessibilityId("ProductName");

            string idText = idBox.GetAttribute("Value.Value") ?? idBox.Text ?? "";
            string nameText = nameBox.GetAttribute("Value.Value") ?? nameBox.Text ?? "";

            Assert.That(idText.Trim(), Is.EqualTo(""),
                $"Product ID should be empty after clear but was '{idText}'");
            Assert.That(nameText.Trim(), Is.EqualTo(""),
                $"Product Name should be empty after clear but was '{nameText}'");
        }

        // ─────────────────────────────────────────
        // PRODUCT DELETE TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_P11_DeleteProduct_ValidName_ShouldSucceed()
        {
            OpenProductMenu("DELETE");
            var productDeleteWindow = _session!.FindElementByName("ProductDelete");

            productDeleteWindow.FindElementByAccessibilityId("ProductName").SendKeys("Updated Product");
            productDeleteWindow.FindElementByAccessibilityId("Searchbtn").Click();
            Thread.Sleep(1000);

            productDeleteWindow.FindElementByAccessibilityId("Deletebtn").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid product delete");
        }

        [Test]
        public void TC_P12_DeleteProduct_InvalidName_ShouldShowError()
        {
            OpenProductMenu("DELETE");
            var productDeleteWindow = _session!.FindElementByName("ProductDelete");

            productDeleteWindow.FindElementByAccessibilityId("ProductName").SendKeys("NonExistentProduct999");
            productDeleteWindow.FindElementByAccessibilityId("Searchbtn").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent product name");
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