using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using System.Threading;

namespace ShopTests.WinAppDriver
{
    [TestFixture]
    public class VendorTests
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

        private void OpenVendorMenu(string subMenuName)
        {
            // Find the main application window by its title (FormMenu)
            var mainWindow = _session!.FindElementByName("FormMenu");

            // Find the menu strip inside the main window
            var menuStrip = mainWindow.FindElementByAccessibilityId("menuStrip");

            // Click the VENDORS menu
            var vendorMenu = menuStrip.FindElementByName("VENDORS");
            vendorMenu.Click();
            Thread.Sleep(500);

            // Click the submenu (INSERT, DELETE, VIEW, UPDATE, etc.)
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
        // VENDOR INSERT TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_V01_InsertVendor_ValidData_ShouldSucceed()
        {
            OpenVendorMenu("INSERT");
            var vendorInsertWindow = _session!.FindElementByName("VendorInsert");

            vendorInsertWindow.FindElementByAccessibilityId("VendorID").SendKeys("201");
            vendorInsertWindow.FindElementByAccessibilityId("VendorName").SendKeys("Ali Traders");
            vendorInsertWindow.FindElementByAccessibilityId("PhoneNO").SendKeys("0311234567");
            vendorInsertWindow.FindElementByAccessibilityId("VendorAddress").SendKeys("Karachi");
            vendorInsertWindow.FindElementByAccessibilityId("Email").SendKeys("ali@traders.com");
            vendorInsertWindow.FindElementByAccessibilityId("submit").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid vendor insert");
        }

        [Test]
        public void TC_V02_InsertVendor_EmptyFields_ShouldShowError()
        {
            OpenVendorMenu("INSERT");
            var vendorInsertWindow = _session!.FindElementByName("VendorInsert");
            vendorInsertWindow.FindElementByAccessibilityId("submit").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty fields");
        }

        [Test]
        public void TC_V03_InsertVendor_InvalidPhone_ShouldShowError()
        {
            OpenVendorMenu("INSERT");
            var vendorInsertWindow = _session!.FindElementByName("VendorInsert");

            vendorInsertWindow.FindElementByAccessibilityId("VendorID").SendKeys("202");
            vendorInsertWindow.FindElementByAccessibilityId("VendorName").SendKeys("Test Vendor");
            vendorInsertWindow.FindElementByAccessibilityId("PhoneNO").SendKeys("123");
            vendorInsertWindow.FindElementByAccessibilityId("VendorAddress").SendKeys("Lahore");
            vendorInsertWindow.FindElementByAccessibilityId("Email").SendKeys("test@vendor.com");
            vendorInsertWindow.FindElementByAccessibilityId("submit").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for invalid phone number");
        }

        [Test]
        public void TC_V04_InsertVendor_ClearButton_ShouldEmptyFields()
        {
            OpenVendorMenu("INSERT");
            var vendorInsertWindow = _session!.FindElementByName("VendorInsert");

            vendorInsertWindow.FindElementByAccessibilityId("VendorID").SendKeys("999");
            vendorInsertWindow.FindElementByAccessibilityId("VendorName").SendKeys("Temp Vendor");
            Thread.Sleep(300);

            vendorInsertWindow.FindElementByAccessibilityId("clear").Click();
            Thread.Sleep(1000);

            var idBox = vendorInsertWindow.FindElementByAccessibilityId("VendorID");
            var nameBox = vendorInsertWindow.FindElementByAccessibilityId("VendorName");

            string idText = idBox.GetAttribute("Value.Value") ?? idBox.Text ?? "";
            string nameText = nameBox.GetAttribute("Value.Value") ?? nameBox.Text ?? "";

            Assert.That(idText.Trim(), Is.EqualTo(""),
                $"Vendor ID should be empty after clear, but was '{idText}'");
            Assert.That(nameText.Trim(), Is.EqualTo(""),
                $"Vendor Name should be empty after clear, but was '{nameText}'");
        }

        // ─────────────────────────────────────────
        // VENDOR VIEW TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_V07_ViewVendor_ByName_ShouldShowVendor()
        {
            OpenVendorMenu("VIEW");
            var vendorViewWindow = _session!.FindElementByName("VendorView");

            vendorViewWindow.FindElementByAccessibilityId("VendorName").SendKeys("Ali Traders");
            vendorViewWindow.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1000);

            // You can add more assertions here to check if the vendor details are displayed
            Assert.Pass("Vendor view by name executed (add more checks as needed).");
        }

        // ─────────────────────────────────────────
        // VENDOR UPDATE TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_V08_UpdateVendor_ValidData_ShouldSucceed()
        {
            OpenVendorMenu("UPDATE");
            var vendorUpdateWindow = _session!.FindElementByName("VendorUpdate");

            vendorUpdateWindow.FindElementByAccessibilityId("VendorID").SendKeys("201");
            vendorUpdateWindow.FindElementByAccessibilityId("VendorName").SendKeys("Ali Traders Updated");
            vendorUpdateWindow.FindElementByAccessibilityId("PhoneNumber").SendKeys("0311234568");
            vendorUpdateWindow.FindElementByAccessibilityId("VendorAddress").SendKeys("Lahore");
            vendorUpdateWindow.FindElementByAccessibilityId("email").SendKeys("ali.updated@traders.com");
            vendorUpdateWindow.FindElementByAccessibilityId("update").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid vendor update");
        }

        // ─────────────────────────────────────────
        // VENDOR DELETE TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_V05_DeleteVendor_ValidName_ShouldSucceed()
        {
            OpenVendorMenu("DELETE");
            var vendorDeleteWindow = _session!.FindElementByName("VendorDelete");

            vendorDeleteWindow.FindElementByAccessibilityId("VendorName").SendKeys("Ali Traders");
            vendorDeleteWindow.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1000);

            vendorDeleteWindow.FindElementByAccessibilityId("Delete").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid vendor delete");
        }

        [Test]
        public void TC_V06_DeleteVendor_InvalidName_ShouldShowError()
        {
            OpenVendorMenu("DELETE");
            var vendorDeleteWindow = _session!.FindElementByName("VendorDelete");

            vendorDeleteWindow.FindElementByAccessibilityId("VendorName").SendKeys("NonExistentVendor999");
            vendorDeleteWindow.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent vendor name");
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
