using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using System.Threading;

namespace ShopTests.WinAppDriver
{
    [TestFixture]
    public class LoginTests
    {
        private WindowsDriver<WindowsElement> _driver;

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

            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            Thread.Sleep(2000);
        }

        [Test]
        public void TC01_ValidLogin_ShouldSucceed()
        {
            _driver.FindElementByAccessibilityId("userName").SendKeys("admin");
            _driver.FindElementByAccessibilityId("password").SendKeys("admin");
            _driver.FindElementByAccessibilityId("loginButton").Click();
            Thread.Sleep(1500);

            var ok = _driver.FindElementByName("OK");
            Assert.That(ok, Is.Not.Null, "Success dialog should appear");
            ok.Click();
        }

        [Test]
        public void TC02_EmptyFields_ShouldShowError()
        {
            _driver.FindElementByAccessibilityId("loginButton").Click();
            Thread.Sleep(1000);

            var ok = _driver.FindElementByName("OK");
            Assert.That(ok, Is.Not.Null, "Error dialog should appear for empty fields");
            ok.Click();
        }

        [Test]
        public void TC03_WrongPassword_ShouldShowError()
        {
            _driver.FindElementByAccessibilityId("userName").SendKeys("admin");
            _driver.FindElementByAccessibilityId("password").SendKeys("wrongpass");
            _driver.FindElementByAccessibilityId("loginButton").Click();
            Thread.Sleep(1000);

            var ok = _driver.FindElementByName("OK");
            Assert.That(ok, Is.Not.Null, "Error dialog should appear for wrong password");
            ok.Click();
        }

        [Test]
        public void TC04_ClearButton_ShouldEmptyFields()
        {
            _driver.FindElementByAccessibilityId("userName").SendKeys("admin");
            _driver.FindElementByAccessibilityId("password").SendKeys("admin");
            Thread.Sleep(300);

            _driver.FindElementByAccessibilityId("clearButton").Click();
            Thread.Sleep(500);

            var userBox = _driver.FindElementByAccessibilityId("userName");
            Assert.That(userBox.Text, Is.EqualTo(""),
                "Username should be empty after clear");
        }

        [TearDown]
        public void TearDown()
        {
            Thread.Sleep(500);
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }
    }
}