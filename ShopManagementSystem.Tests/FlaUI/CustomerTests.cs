using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.UIA3;
using NUnit.Framework;
using System.Threading;

namespace ShopManagementSystem.Tests
{
    [TestFixture]
    public class CustomerTests
    {
        private Application _app;
        private UIA3Automation _automation;
        private Window _mainWindow;

        // UPDATE THIS PATH to your actual .exe path
        private readonly string _appPath =
            @"C:\Users\taha2\Downloads\Shop-Management-System-19032026-113216am\Shop-Management-System-master-09052022-094213am\ShopManagementSystem\bin\Debug\ShopManagementSystem.exe";
        [SetUp]
        public void Setup()
        {
            // Launch app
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

        // ─────────────────────────────────────────
        // CUSTOMER INSERT TESTS
        // ─────────────────────────────────────────

        // TC-C01: Insert customer with all valid fields
        [Test]
        public void TC_C01_InsertCustomer_ValidData_ShouldSucceed()
        {
            // Open Customer > Insert
            var custMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("CUSTOMERS")).AsMenuItem();
            custMenu.Click();
            Thread.Sleep(500);

            var insertMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("INSERT")).AsMenuItem();
            insertMenu.Click();
            Thread.Sleep(1000);

            // Fill form
            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("customerId")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerName")).AsTextBox();
            var phoneBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("phno")).AsTextBox();
            var addrBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerAddress")).AsTextBox();
            var emailBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerEmail")).AsTextBox();
            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("submitButton")).AsButton();

            idBox.Text = "301";
            nameBox.Text = "Ahmed Ali";
            phoneBox.Text = "0301234567";
            addrBox.Text = "Karachi";
            emailBox.Text = "ahmed@test.com";

            submitBtn.Click();
            Thread.Sleep(1000);

            // Check success dialog appeared
            bool dialogFound = false;
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                if (ok != null)
                {
                    dialogFound = true;
                    ok.AsButton().Click();
                    break;
                }
            }

            Assert.That(dialogFound, Is.True,
                "Success dialog should appear after valid insert");
        }

        // TC-C02: Insert customer with empty fields
        [Test]
        public void TC_C02_InsertCustomer_EmptyFields_ShouldShowError()
        {
            // Open Customer > Insert
            var custMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("CUSTOMERS")).AsMenuItem();
            custMenu.Click();
            Thread.Sleep(500);

            var insertMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("INSERT")).AsMenuItem();
            insertMenu.Click();
            Thread.Sleep(1000);

            // Click submit without filling anything
            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("submitButton")).AsButton();
            submitBtn.Click();
            Thread.Sleep(1000);

            // Error dialog should appear
            bool dialogFound = false;
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                if (ok != null)
                {
                    dialogFound = true;
                    ok.AsButton().Click();
                    break;
                }
            }

            Assert.That(dialogFound, Is.True,
                "Error dialog should appear for empty fields");
        }

        // TC-C03: Insert customer with invalid phone number
        [Test]
        public void TC_C03_InsertCustomer_InvalidPhone_ShouldShowError()
        {
            // Open Customer > Insert
            var custMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("CUSTOMERS")).AsMenuItem();
            custMenu.Click();
            Thread.Sleep(500);

            var insertMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("INSERT")).AsMenuItem();
            insertMenu.Click();
            Thread.Sleep(1000);

            // Fill form with invalid phone
            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("customerId")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerName")).AsTextBox();
            var phoneBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("phno")).AsTextBox();
            var addrBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerAddress")).AsTextBox();
            var emailBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerEmail")).AsTextBox();
            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("submitButton")).AsButton();

            idBox.Text = "302";
            nameBox.Text = "Test User";
            phoneBox.Text = "12345";        // invalid - less than 10 digits
            addrBox.Text = "Lahore";
            emailBox.Text = "test@test.com";

            submitBtn.Click();
            Thread.Sleep(1000);

            // Error dialog should appear
            bool dialogFound = false;
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                if (ok != null)
                {
                    dialogFound = true;
                    ok.AsButton().Click();
                    break;
                }
            }

            Assert.That(dialogFound, Is.True,
                "Error dialog should appear for invalid phone number");
        }

        // TC-C04: Clear button should empty all fields
        [Test]
        public void TC_C04_InsertCustomer_ClearButton_ShouldEmptyFields()
        {
            // Open Customer > Insert
            var custMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("CUSTOMERS")).AsMenuItem();
            custMenu.Click();
            Thread.Sleep(500);

            var insertMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("INSERT")).AsMenuItem();
            insertMenu.Click();
            Thread.Sleep(1000);

            // Fill some fields
            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("customerId")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerName")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("clearButton")).AsButton();

            idBox.Text = "999";
            nameBox.Text = "Test Name";
            Thread.Sleep(300);

            // Click clear
            clearBtn.Click();
            Thread.Sleep(500);

            // Verify fields are empty
            Assert.That(idBox.Text, Is.EqualTo(""),
                "Customer ID should be empty after clear");
            Assert.That(nameBox.Text, Is.EqualTo(""),
                "Customer Name should be empty after clear");
        }

        // ─────────────────────────────────────────
        // CUSTOMER DELETE TESTS
        // ─────────────────────────────────────────

        // TC-C05: Delete customer with valid name
        [Test]
        public void TC_C05_DeleteCustomer_ValidName_ShouldSucceed()
        {
            // Open Customer > Delete
            var custMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("CUSTOMERS")).AsMenuItem();
            custMenu.Click();
            Thread.Sleep(500);

            var deleteMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("DELETE")).AsMenuItem();
            deleteMenu.Click();
            Thread.Sleep(1000);

            // Find search box and search button
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerName")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Search")).AsButton();

            // Use a customer name that exists in your DB
            nameBox.Text = "Ahmed Ali";
            searchBtn.Click();
            Thread.Sleep(1000);

            // Click delete button
            var deleteBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Delete")).AsButton();
            deleteBtn.Click();
            Thread.Sleep(1000);

            // Check success dialog
            bool dialogFound = false;
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                if (ok != null)
                {
                    dialogFound = true;
                    ok.AsButton().Click();
                    break;
                }
            }

            Assert.That(dialogFound, Is.True,
                "Success dialog should appear after delete");
        }

        // TC-C06: Delete customer with invalid name
        [Test]
        public void TC_C06_DeleteCustomer_InvalidName_ShouldShowError()
        {
            // Open Customer > Delete
            var custMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("CUSTOMERS")).AsMenuItem();
            custMenu.Click();
            Thread.Sleep(500);

            var deleteMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("DELETE")).AsMenuItem();
            deleteMenu.Click();
            Thread.Sleep(1000);

            // Search for non-existent customer
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("CustomerName")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Search")).AsButton();

            nameBox.Text = "NonExistentCustomer999";
            searchBtn.Click();
            Thread.Sleep(1000);

            // Error dialog should appear
            bool dialogFound = false;
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                if (ok != null)
                {
                    dialogFound = true;
                    ok.AsButton().Click();
                    break;
                }
            }

            Assert.That(dialogFound, Is.True,
                "Error dialog should appear for invalid customer name");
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