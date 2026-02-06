using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAutomation.Pages;
using System;

namespace SeleniumAutomation.Tests
{
    public class ClientSideDelayTests
    {
        private IWebDriver driver;
        private ClientSideDelayPage clientSideDelayPage;

        [SetUp]
        public void SetUp()
        {
            // Initialize ChromeDriver
            driver = new ChromeDriver();
            
            // Maximize the window
            driver.Manage().Window.Maximize();
            
            // Initialize the Page Object
            clientSideDelayPage = new ClientSideDelayPage(driver);
            
            // Navigate to Client Side Delay page
            clientSideDelayPage.NavigateToPage();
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
        public void VerifyClientSideDelayPage()
        {
            // Step 1: Verify page is displayed
            Assert.That(clientSideDelayPage.IsPageDisplayed(), Is.True, "Client Side Delay page is not displayed");

            // Step 2: Click the button
            clientSideDelayPage.ClickButton();

            // Step 3: Assert loading indicator appears
            Assert.That(clientSideDelayPage.IsLoadingIndicatorDisplayed(), Is.True, "Loading indicator is not displayed");

            // Step 4: Wait for loading to finish
            clientSideDelayPage.WaitForLoadingToFinish();

            // Step 5: Assert banner text equals "Data calculated on the client side."
            string actualText = clientSideDelayPage.GetResultText();
            string expectedText = "Data calculated on the client side.";
            Assert.That(actualText, Is.EqualTo(expectedText), "Result text does not match expected text");
        }
    }
}
