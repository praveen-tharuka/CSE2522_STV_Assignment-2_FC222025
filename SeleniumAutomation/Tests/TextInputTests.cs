using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAutomation.Pages;
using System;
using System.Collections.Generic;

namespace SeleniumAutomation.Tests
{
    public class TextInputTests
    {
        private IWebDriver driver;
        private TextInputPage textInputPage;

        [SetUp]
        public void SetUp()
        {
            // Initialize ChromeDriver
            driver = new ChromeDriver();
            
            // Maximize the window
            driver.Manage().Window.Maximize();
            
            // Initialize the Page Object
            textInputPage = new TextInputPage(driver);
            
            // Navigate to Text Input page
            textInputPage.NavigateToPage();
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
        public void VerifyTextInputPageFunctionality()
        {
            // Step 1: Verify Text Input page is displayed
            Assert.That(textInputPage.IsPageDisplayed(), Is.True, "Text Input page is not displayed");

            // Step 2: Verify textbox and button are visible
            Assert.That(textInputPage.IsTextboxDisplayed(), Is.True, "Textbox is not visible");
            Assert.That(textInputPage.IsButtonDisplayed(), Is.True, "Button is not visible");

            // Step 3: Enter random text into textbox
            string randomText = GenerateRandomText();
            textInputPage.EnterTextInTextbox(randomText);

            // Step 4: Click the button
            textInputPage.ClickButton();

            // Step 5: Assert that the button text changes to the entered text
            string actualButtonText = textInputPage.GetButtonText();
            Assert.That(actualButtonText, Is.EqualTo(randomText), "Button text does not match the entered text");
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
    }
}
