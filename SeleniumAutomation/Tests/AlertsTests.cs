using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAutomation.Pages;
using System;

namespace SeleniumAutomation.Tests
{
    public class AlertsTests
    {
        private IWebDriver driver;
        private AlertsPage alertsPage;

        [SetUp]
        public void SetUp()
        {
            // Initialize ChromeDriver
            driver = new ChromeDriver();
            
            // Maximize the window
            driver.Manage().Window.Maximize();
            
            // Initialize the Page Object
            alertsPage = new AlertsPage(driver);
            
            // Navigate to Alerts page
            alertsPage.NavigateToPage();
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

        /// <summary>
        /// Helper method to generate random text
        /// </summary>
        private string GenerateRandomText()
        {
            string allowedCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            int length = random.Next(5, 15); // Random length between 5-15 characters
            
            char[] randomText = new char[length];
            for (int i = 0; i < length; i++)
            {
                randomText[i] = allowedCharacters[random.Next(allowedCharacters.Length)];
            }
            
            return new string(randomText);
        }

        [Test]
        public void VerifyAlertsPage()
        {
            // Step 1: Verify Alerts page is displayed
            Assert.That(alertsPage.IsPageDisplayed(), Is.True, "Alerts page is not displayed");

            // Step 2: Assert alert, confirm, and prompt buttons are visible
            Assert.That(alertsPage.IsAlertButtonDisplayed(), Is.True, "Alert button is not visible");
            Assert.That(alertsPage.IsConfirmButtonDisplayed(), Is.True, "Confirm button is not visible");
            Assert.That(alertsPage.IsPromptButtonDisplayed(), Is.True, "Prompt button is not visible");
        }

        [Test]
        public void VerifyAlertText()
        {
            // Step 1: Click Alert button
            alertsPage.ClickAlertButton();

            // Step 2: Switch to alert
            string actualAlertText = alertsPage.GetAlertText();

            // Step 3: Assert alert text equals "Today is a working day or less likely a holiday"
            string expectedAlertText = "Today is a working day or less likely a holiday";
            Assert.That(actualAlertText, Is.EqualTo(expectedAlertText), "Alert text does not match expected text");

            // Step 4: Accept the alert
            alertsPage.AcceptAlert();

            // Step 5: Assert alert is closed
            Assert.That(alertsPage.IsAlertPresent(), Is.False, "Alert is still present after acceptance");
        }

        [Test]
        public void VerifyConfirmAlertAndDependentAlerts()
        {
            // Step 1: Click Confirm button
            alertsPage.ClickConfirmButton();

            // Step 2: Assert confirm alert text equals "Today is Friday. Do you Agree?"
            string actualConfirmText = alertsPage.GetAlertText();
            string expectedConfirmText = "Today is Friday. Do you Agree?";
            Assert.That(actualConfirmText, Is.EqualTo(expectedConfirmText), "Confirm alert text does not match expected text");

            // Scenario 1: Accept alert
            alertsPage.AcceptAlert();

            // Step 3a: Assert next alert text equals "Yes"
            string actualYesAlertText = alertsPage.GetAlertText();
            string expectedYesText = "Yes";
            Assert.That(actualYesAlertText, Is.EqualTo(expectedYesText), "Yes alert text does not match expected text");

            // Step 4a: Accept alert
            alertsPage.AcceptAlert();

            // Scenario 2: Click Confirm again
            alertsPage.ClickConfirmButton();

            // Get the confirm alert text again
            actualConfirmText = alertsPage.GetAlertText();
            Assert.That(actualConfirmText, Is.EqualTo(expectedConfirmText), "Confirm alert text on second attempt does not match expected text");

            // Step 3b: Dismiss alert
            alertsPage.DismissAlert();

            // Step 4b: Assert next alert text equals "No"
            string actualNoAlertText = alertsPage.GetAlertText();
            string expectedNoText = "No";
            Assert.That(actualNoAlertText, Is.EqualTo(expectedNoText), "No alert text does not match expected text");

            // Step 5b: Accept alert
            alertsPage.AcceptAlert();
        }

        [Test]
        public void VerifyPromptAlert()
        {
            // Scenario 1: Accept prompt with text
            // Step 1: Click Prompt button
            alertsPage.ClickPromptButton();

            // Step 2: Enter random text into prompt
            string randomText1 = GenerateRandomText();
            alertsPage.SendTextToPrompt(randomText1);

            // Step 3: Accept alert
            alertsPage.AcceptAlert();

            // Step 4: Assert next alert text equals "user value <entered text>"
            string actualAlertText1 = alertsPage.GetAlertText();
            string expectedAlertText1 = $"user value {randomText1}";
            Assert.That(actualAlertText1, Is.EqualTo(expectedAlertText1), "Prompt result text does not match expected text");

            // Accept the result alert
            alertsPage.AcceptAlert();

            // Scenario 2: Dismiss prompt
            // Step 1: Click Prompt button
            alertsPage.ClickPromptButton();

            // Step 2: Enter random text
            string randomText2 = GenerateRandomText();
            alertsPage.SendTextToPrompt(randomText2);

            // Step 3: Dismiss alert
            alertsPage.DismissAlert();

            // Step 4: Assert next alert text equals "user value - No answer"
            string actualAlertText2 = alertsPage.GetAlertText();
            string expectedAlertText2 = "user value - No answer";
            Assert.That(actualAlertText2, Is.EqualTo(expectedAlertText2), "Prompt dismiss result text does not match expected text");

            // Step 5: Accept the result alert
            alertsPage.AcceptAlert();
        }
    }
}
