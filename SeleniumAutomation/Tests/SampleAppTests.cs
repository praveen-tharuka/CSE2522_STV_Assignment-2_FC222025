using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAutomation.Pages;
using System;
using System.Collections.Generic;

namespace SeleniumAutomation.Tests
{
    public class SampleAppTests
    {
        private IWebDriver driver;
        private SampleAppPage sampleAppPage;

        [SetUp]
        public void SetUp()
        {
            // Initialize ChromeDriver
            driver = new ChromeDriver();
            
            // Maximize the window
            driver.Manage().Window.Maximize();
            
            // Initialize the Page Object
            sampleAppPage = new SampleAppPage(driver);
            
            // Navigate to Sample App page
            sampleAppPage.NavigateToPage();
        }

        [TearDown]
        public void TearDown()
        {
            // Close the browser
            if (driver != null)
            {
                driver.Dispose();
            }
        }

        [Test]
        public void VerifySampleAppPageElements()
        {
            // Step 1: Verify Sample App page is displayed
            Assert.That(sampleAppPage.IsPageDisplayed(), Is.True, "Sample App page is not displayed");

            // Step 2: Assert that username field, password field, and login button are visible
            Assert.That(sampleAppPage.IsUsernameInputDisplayed(), Is.True, "Username field is not visible");
            Assert.That(sampleAppPage.IsPasswordInputDisplayed(), Is.True, "Password field is not visible");
            Assert.That(sampleAppPage.IsLoginButtonDisplayed(), Is.True, "Login button is not visible");
        }

        [Test]
        public void VerifySuccessfulLogin()
        {
            // Step 1: Enter correct username
            string username = "student";
            sampleAppPage.EnterUsername(username);

            // Step 2: Enter correct password
            string password = "Password123";
            sampleAppPage.EnterPassword(password);

            // Step 3: Click Login
            sampleAppPage.ClickLoginButton();

            // Step 4: Assert that welcome message is displayed
            Assert.That(sampleAppPage.IsWelcomeMessageDisplayed(), Is.True, "Welcome message is not displayed");
        }

        [Test]
        public void VerifyUnsuccessfulLogin()
        {
            // Step 1: Enter correct username
            string username = "student";
            sampleAppPage.EnterUsername(username);

            // Step 2: Enter incorrect password
            string incorrectPassword = "WrongPassword123";
            sampleAppPage.EnterPassword(incorrectPassword);

            // Step 3: Click Login
            sampleAppPage.ClickLoginButton();

            // Step 4: Assert that "Invalid username/password" message is displayed
            Assert.That(sampleAppPage.IsInvalidCredentialsMessageDisplayed(), Is.True, "Invalid credentials message is not displayed");
        }
    }
}
