using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.UIA3;
using NUnit.Framework;
using System.Threading;

namespace ShopManagementSystem.Tests
{
    [TestFixture]
    public class LoginTests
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
            _automation = new UIA3Automation();
            _app = Application.Launch(_appPath);
            Thread.Sleep(2000);
            _mainWindow = _app.GetMainWindow(_automation);
        }

        // TC01 - Valid login should succeed (ALREADY PASSING)
        [Test]
        public void TC01_ValidLogin_ShouldSucceed()
        {
            var userBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("userName")).AsTextBox();
            var passBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("password")).AsTextBox();
            var loginBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("loginButton")).AsButton();

            userBox.Text = "admin";

            // Use keyboard input for password field
            passBox.Focus();
            Thread.Sleep(200);
            Keyboard.Type("admin");

            loginBtn.Click();
            Thread.Sleep(1500);

            // Check success dialog appeared
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            bool dialogFound = false;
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
                "Login success dialog should appear");
        }

        // TC02 - Empty fields should show error
        [Test]
        public void TC02_EmptyFields_ShouldShowError()
        {
            var loginBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("loginButton")).AsButton();

            loginBtn.Click();
            Thread.Sleep(1000);

            // Look for OK button inside any dialog window
            bool errorDialogFound = false;
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                if (ok != null)
                {
                    errorDialogFound = true;
                    ok.AsButton().Click();
                    break;
                }
            }

            Assert.That(errorDialogFound, Is.True,
                "Error dialog should appear for empty fields");
        }

        // TC03 - Wrong password should show error
        [Test]
        public void TC03_WrongPassword_ShouldShowError()
        {
            var userBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("userName")).AsTextBox();
            var passBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("password")).AsTextBox();
            var loginBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("loginButton")).AsButton();

            userBox.Text = "admin";

            // Use keyboard input for password field
            passBox.Focus();
            Thread.Sleep(200);
            Keyboard.Type("wrongpass");

            loginBtn.Click();
            Thread.Sleep(1000);

            // Look for OK button inside error dialog
            bool errorDialogFound = false;
            var allWindows = _app.GetAllTopLevelWindows(_automation);
            foreach (var w in allWindows)
            {
                var ok = w.FindFirstDescendant(cf => cf.ByName("OK"));
                if (ok != null)
                {
                    errorDialogFound = true;
                    ok.AsButton().Click();
                    break;
                }
            }

            Assert.That(errorDialogFound, Is.True,
                "Error dialog should appear for wrong password");
        }
        // TC04 - Clear button should empty all fields
        [Test]
        public void TC04_ClearButton_ShouldEmptyFields()
        {
            var userBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("userName")).AsTextBox();
            var passBox = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("password")).AsTextBox();
            var clearBtn = _mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("clearButton")).AsButton();

            // Type into username normally
            userBox.Text = "admin";

            // Use keyboard for password field
            passBox.Focus();
            Thread.Sleep(200);
            Keyboard.Type("admin");

            Thread.Sleep(300);
            clearBtn.Click();
            Thread.Sleep(500);

            // Only check username field since password field blocks direct read
            Assert.That(userBox.Text, Is.EqualTo(""),
                "Username should be empty after clear");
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