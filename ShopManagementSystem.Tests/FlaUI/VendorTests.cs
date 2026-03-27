using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.UIA3;
using NUnit.Framework;
using System.Threading;

namespace ShopManagementSystem.Tests
{
    [TestFixture]
    public class VendorTests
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

        // Helper to open a Vendor sub-menu
        private void OpenVendorMenu(string subMenuName)
        {
            var vendorMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("VENDORS")).AsMenuItem();
            vendorMenu.Click();
            Thread.Sleep(500);

            var subMenu = _mainWindow.FindFirstDescendant(
                cf => cf.ByName(subMenuName)).AsMenuItem();
            subMenu.Click();
            Thread.Sleep(1000);
        }

        // Helper to check if any dialog with OK appeared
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
        // VENDOR INSERT TESTS
        // ─────────────────────────────────────────

        // TC-V01: Insert vendor with all valid fields
        [Test]
        public void TC_V01_InsertVendor_ValidData_ShouldSucceed()
        {
            OpenVendorMenu("INSERT");

            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorID")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorName")).AsTextBox();
            var phoneBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("PhoneNO")).AsTextBox();
            var addrBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorAddress")).AsTextBox();
            var emailBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Email")).AsTextBox();
            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("submit")).AsButton();

            idBox.Text = "201";
            nameBox.Text = "Ali Traders";
            phoneBox.Text = "0311234567";
            addrBox.Text = "Karachi";
            emailBox.Text = "ali@traders.com";

            submitBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid vendor insert");
        }

        // TC-V02: Insert vendor with empty fields
        [Test]
        public void TC_V02_InsertVendor_EmptyFields_ShouldShowError()
        {
            OpenVendorMenu("INSERT");

            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("submit")).AsButton();
            submitBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for empty fields");
        }

        // TC-V03: Insert vendor with invalid phone number
        [Test]
        public void TC_V03_InsertVendor_InvalidPhone_ShouldShowError()
        {
            OpenVendorMenu("INSERT");

            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorID")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorName")).AsTextBox();
            var phoneBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("PhoneNO")).AsTextBox();
            var addrBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorAddress")).AsTextBox();
            var emailBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Email")).AsTextBox();
            var submitBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("submit")).AsButton();

            idBox.Text = "202";
            nameBox.Text = "Test Vendor";
            phoneBox.Text = "123";           // invalid - too short
            addrBox.Text = "Lahore";
            emailBox.Text = "test@vendor.com";

            submitBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for invalid phone number");
        }

        // TC-V04: Clear button should empty all fields
        [Test]
        public void TC_V04_InsertVendor_ClearButton_ShouldEmptyFields()
        {
            OpenVendorMenu("INSERT");

            var idBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorID")).AsTextBox();
            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorName")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("clear")).AsButton();

            idBox.Text = "999";
            nameBox.Text = "Temp Vendor";
            Thread.Sleep(300);

            clearBtn.Click();
            Thread.Sleep(500);

            Assert.That(idBox.Text, Is.EqualTo(""),
                "Vendor ID should be empty after clear");
            Assert.That(nameBox.Text, Is.EqualTo(""),
                "Vendor Name should be empty after clear");
        }

        // ─────────────────────────────────────────
        // VENDOR DELETE TESTS
        // ─────────────────────────────────────────

        // TC-V05: Delete vendor with valid name
        [Test]
        public void TC_V05_DeleteVendor_ValidName_ShouldSucceed()
        {
            OpenVendorMenu("DELETE");

            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorName")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Search")).AsButton();

            // Use a vendor that exists — run TC-V01 first to insert "Ali Traders"
            nameBox.Text = "Ali Traders";
            searchBtn.Click();
            Thread.Sleep(1000);

            var deleteBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Delete")).AsButton();
            deleteBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Success dialog should appear after valid vendor delete");
        }

        // TC-V06: Delete vendor with invalid name
        [Test]
        public void TC_V06_DeleteVendor_InvalidName_ShouldShowError()
        {
            OpenVendorMenu("DELETE");

            var nameBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("VendorName")).AsTextBox();
            var searchBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("Search")).AsButton();

            nameBox.Text = "NonExistentVendor999";
            searchBtn.Click();
            Thread.Sleep(1000);

            Assert.That(DismissDialog(), Is.True,
                "Error dialog should appear for non-existent vendor name");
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
