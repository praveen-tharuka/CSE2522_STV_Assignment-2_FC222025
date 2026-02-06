using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Pages
{
    public class TextInputPage
    {
        private IWebDriver driver;
        private const string PageUrl = "https://uitestingplayground.com/textinput";

        // Locators
        private By TextboxLocator = By.Id("newButtonName");
        private By ButtonLocator = By.Id("updatingButton");

        public TextInputPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        /// <summary>
        /// Navigate to the Text Input page
        /// </summary>
        public void NavigateToPage()
        {
            driver.Navigate().GoToUrl(PageUrl);
            WaitForPageLoad();
        }

        /// <summary>
        /// Check if the page is loaded
        /// </summary>
        public bool IsPageDisplayed()
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(d => d.FindElement(TextboxLocator));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if textbox is displayed
        /// </summary>
        public bool IsTextboxDisplayed()
        {
            return GetTextbox().Displayed;
        }

        /// <summary>
        /// Check if button is displayed
        /// </summary>
        public bool IsButtonDisplayed()
        {
            return GetButton().Displayed;
        }

        /// <summary>
        /// Enter text into the textbox
        /// </summary>
        public void EnterTextInTextbox(string text)
        {
            IWebElement textbox = GetTextbox();
            textbox.Clear();
            textbox.SendKeys(text);
        }

        /// <summary>
        /// Click the button
        /// </summary>
        public void ClickButton()
        {
            GetButton().Click();
        }

        /// <summary>
        /// Get the button text
        /// </summary>
        public string GetButtonText()
        {
            return GetButton().Text;
        }

        /// <summary>
        /// Private helper method to get the textbox element
        /// </summary>
        private IWebElement GetTextbox()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(TextboxLocator));
        }

        /// <summary>
        /// Private helper method to get the button element
        /// </summary>
        private IWebElement GetButton()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(ButtonLocator));
        }

        /// <summary>
        /// Private helper method to wait for page load
        /// </summary>
        private void WaitForPageLoad()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(TextboxLocator));
        }
    }
}
