using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using System.Threading;

namespace ShopTests.WinAppDriver
{
    [TestFixture]
    public class CustomerTests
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
            Thread.Sleep(3000);

            // Login first
            _driver.FindElementByAccessibilityId("userName").SendKeys("admin");
            _driver.FindElementByAccessibilityId("password").SendKeys("admin");
            _driver.FindElementByAccessibilityId("loginButton").Click();
            Thread.Sleep(2000);

            // Dismiss login success dialog
            try
            {
                var ok = _driver.FindElementByName("OK");
                ok.Click();
                Thread.Sleep(1000);
            }
            catch { }

            // Create session to the main window after login
            var desktopOptions = new AppiumOptions();
            desktopOptions.AddAdditionalCapability("app", "Root");
            desktopOptions.AddAdditionalCapability("deviceName", "WindowsPC");
            desktopOptions.AddAdditionalCapability("platformName", "Windows");

            _session = new WindowsDriver<WindowsElement>(
                new Uri("http://127.0.0.1:4723"), desktopOptions);
            Thread.Sleep(1000);
        }

        private void OpenCustomerMenu(string subMenuName)
        {
            try
            {
                // Find the main application window
                var mainWindow = _session!.FindElementByName("FormMenu");

                // Find CUSTOMERS menu item within the main window
                var custMenu = mainWindow.FindElementByName("CUSTOMERS");
                custMenu.Click();
                Thread.Sleep(1000);

                // Find the submenu
                var subMenu = mainWindow.FindElementByName(subMenuName);
                subMenu.Click();
                Thread.Sleep(1500);
            }
            catch (Exception ex)
            {
                // Alternative approach - use XPath
                try
                {
                    var custMenu = _session!.FindElementByXPath($"//MenuItem[@Name='CUSTOMERS']");
                    custMenu.Click();
                    Thread.Sleep(1000);

                    var subMenu = _session.FindElementByXPath($"//MenuItem[@Name='{subMenuName}']");
                    subMenu.Click();
                    Thread.Sleep(1500);
                }
                catch
                {
                    // Last resort - use accessibility ID if available
                    var custMenu = _session!.FindElementByAccessibilityId("cUSTOMERSToolStripMenuItem");
                    custMenu.Click();
                    Thread.Sleep(1000);

                    var subMenu = _session.FindElementByName(subMenuName);
                    subMenu.Click();
                    Thread.Sleep(1500);
                }
            }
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
        // CUSTOMER INSERT TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_C01_InsertCustomer_ValidData_ShouldSucceed()
        {
            OpenCustomerMenu("INSERT");

            _session!.FindElementByAccessibilityId("customerId").SendKeys("301");
            _session.FindElementByAccessibilityId("CustomerName").SendKeys("Ahmed Ali");
            _session.FindElementByAccessibilityId("phno").SendKeys("0301234567");
            _session.FindElementByAccessibilityId("CustomerAddress").SendKeys("Karachi");
            _session.FindElementByAccessibilityId("CustomerEmail").SendKeys("ahmed@test.com");
            _session.FindElementByAccessibilityId("submitButton").Click();
            Thread.Sleep(1500);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid insert");
        }

        [Test]
        public void TC_C02_InsertCustomer_EmptyFields_ShouldShowError()
        {
            OpenCustomerMenu("INSERT");

            _session!.FindElementByAccessibilityId("submitButton").Click();
            Thread.Sleep(1500);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty fields");
        }

        [Test]
        public void TC_C03_InsertCustomer_InvalidPhone_ShouldShowError()
        {
            OpenCustomerMenu("INSERT");

            _session!.FindElementByAccessibilityId("customerId").SendKeys("302");
            _session.FindElementByAccessibilityId("CustomerName").SendKeys("Test User");
            _session.FindElementByAccessibilityId("phno").SendKeys("12345");
            _session.FindElementByAccessibilityId("CustomerAddress").SendKeys("Lahore");
            _session.FindElementByAccessibilityId("CustomerEmail").SendKeys("test@test.com");
            _session.FindElementByAccessibilityId("submitButton").Click();
            Thread.Sleep(1500);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for invalid phone number");
        }


        [Test]
        public void TC_C04_InsertCustomer_ClearButton_ShouldEmptyFields()
        {
            OpenCustomerMenu("INSERT");

            // Find the CustomerInsert window
            var customerInsertWindow = _session!.FindElementByName("CustomerInsert");

            customerInsertWindow.FindElementByAccessibilityId("customerId").SendKeys("999");
            customerInsertWindow.FindElementByAccessibilityId("CustomerName").SendKeys("Test Name");
            Thread.Sleep(500);

            // Click the clear button inside the CustomerInsert window
            var clearButton = customerInsertWindow.FindElementByAccessibilityId("clearButton");
            clearButton.Click();
            Thread.Sleep(2000);

            // Refetch the elements after clicking clear
            var idBox = customerInsertWindow.FindElementByAccessibilityId("customerId");
            var nameBox = customerInsertWindow.FindElementByAccessibilityId("CustomerName");

            string idText = idBox.GetAttribute("Value.Value") ?? idBox.Text ?? "";
            string nameText = nameBox.GetAttribute("Value.Value") ?? nameBox.Text ?? "";

            TestContext.WriteLine($"CustomerId after clear: '{idText}'");
            TestContext.WriteLine($"CustomerName after clear: '{nameText}'");

            Assert.That(idText.Trim(), Is.EqualTo(""),
                $"Customer ID should be empty after clear, but was '{idText}'");
            Assert.That(nameText.Trim(), Is.EqualTo(""),
                $"Customer Name should be empty after clear, but was '{nameText}'");
        }




        // ─────────────────────────────────────────
        // CUSTOMER DELETE TESTS
        // ─────────────────────────────────────────

        [Test]
        public void TC_C05_DeleteCustomer_ValidName_ShouldSucceed()
        {
            OpenCustomerMenu("DELETE");

            _session!.FindElementByAccessibilityId("CustomerName").SendKeys("Ahmed Ali");
            _session.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1500);

            _session.FindElementByAccessibilityId("Delete").Click();
            Thread.Sleep(1500);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after delete");
        }

        [Test]
        public void TC_C06_DeleteCustomer_InvalidName_ShouldShowError()
        {
            OpenCustomerMenu("DELETE");

            _session!.FindElementByAccessibilityId("CustomerName").SendKeys("NonExistentCustomer999");
            _session.FindElementByAccessibilityId("Search").Click();
            Thread.Sleep(1500);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for invalid customer name");
        }

        [TearDown]
        public void TearDown()
        {
            Thread.Sleep(1000);
            if (_session != null)
            {
                _session.Quit();
                _session.Dispose();
                _session = null;
            }
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }
    }
}