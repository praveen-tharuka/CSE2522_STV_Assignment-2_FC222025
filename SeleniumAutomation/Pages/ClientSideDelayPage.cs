using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Pages
{
    public class ClientSideDelayPage
    {
        private IWebDriver driver;
        private const string PageUrl = "https://uitestingplayground.com/clientdelay";

        // Locators
        private By ButtonLocator = By.Id("ajaxButton");
        private By LoadingIndicatorLocator = By.Id("spinner");
        private By ResultBannerLocator = By.Id("result");

        public ClientSideDelayPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        /// <summary>
        /// Navigate to the Client Side Delay page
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
                wait.Until(d => d.FindElement(ButtonLocator));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Click the button that triggers client side logic
        /// </summary>
        public void ClickButton()
        {
            GetButton().Click();
        }

        /// <summary>
        /// Check if loading indicator is displayed
        /// </summary>
        public bool IsLoadingIndicatorDisplayed()
        {
            try
            {
                return GetLoadingIndicator().Displayed;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Wait until loading indicator disappears
        /// </summary>
        public void WaitForLoadingToFinish()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(d =>
            {
                try
                {
                    IWebElement spinner = d.FindElement(LoadingIndicatorLocator);
                    return !spinner.Displayed;
                }
                catch
                {
                    return true;
                }
            });
        }

        /// <summary>
        /// Get the result banner text
        /// </summary>
        public string GetResultText()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(ResultBannerLocator).Displayed);
            return GetResultBanner().Text;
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
        /// Private helper method to get the loading indicator element
        /// </summary>
        private IWebElement GetLoadingIndicator()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(LoadingIndicatorLocator));
        }

        /// <summary>
        /// Private helper method to get the result banner element
        /// </summary>
        private IWebElement GetResultBanner()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(ResultBannerLocator));
        }

        /// <summary>
        /// Private helper method to wait for page load
        /// </summary>
        private void WaitForPageLoad()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(ButtonLocator));
        }
    }
}
