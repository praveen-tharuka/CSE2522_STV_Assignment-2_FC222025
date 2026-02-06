using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Pages
{
    public class AlertsPage
    {
        private IWebDriver driver;
        private const string PageUrl = "https://uitestingplayground.com/alerts";

        // Locators
        private By AlertButtonLocator = By.Id("alertButton");
        private By ConfirmButtonLocator = By.Id("confirmButton");
        private By PromptButtonLocator = By.Id("promptButton");

        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        /// <summary>
        /// Navigate to the Alerts page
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
                wait.Until(d => d.FindElement(AlertButtonLocator));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if alert button is displayed
        /// </summary>
        public bool IsAlertButtonDisplayed()
        {
            return GetAlertButton().Displayed;
        }

        /// <summary>
        /// Check if confirm button is displayed
        /// </summary>
        public bool IsConfirmButtonDisplayed()
        {
            return GetConfirmButton().Displayed;
        }

        /// <summary>
        /// Check if prompt button is displayed
        /// </summary>
        public bool IsPromptButtonDisplayed()
        {
            return GetPromptButton().Displayed;
        }

        /// <summary>
        /// Click the alert button
        /// </summary>
        public void ClickAlertButton()
        {
            GetAlertButton().Click();
        }

        /// <summary>
        /// Click the confirm button
        /// </summary>
        public void ClickConfirmButton()
        {
            GetConfirmButton().Click();
        }

        /// <summary>
        /// Click the prompt button
        /// </summary>
        public void ClickPromptButton()
        {
            GetPromptButton().Click();
        }

        /// <summary>
        /// Get the alert text
        /// </summary>
        public string GetAlertText()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IAlert alert = wait.Until(d =>
            {
                try
                {
                    return driver.SwitchTo().Alert();
                }
                catch
                {
                    return null;
                }
            });
            return alert?.Text ?? string.Empty;
        }

        /// <summary>
        /// Accept the alert
        /// </summary>
        public void AcceptAlert()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IAlert alert = wait.Until(d =>
            {
                try
                {
                    return driver.SwitchTo().Alert();
                }
                catch
                {
                    return null;
                }
            });
            alert?.Accept();
        }

        /// <summary>
        /// Dismiss/Cancel the alert
        /// </summary>
        public void DismissAlert()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IAlert alert = wait.Until(d =>
            {
                try
                {
                    return driver.SwitchTo().Alert();
                }
                catch
                {
                    return null;
                }
            });
            alert?.Dismiss();
        }

        /// <summary>
        /// Send text to the prompt alert
        /// </summary>
        public void SendTextToPrompt(string text)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IAlert alert = wait.Until(d =>
            {
                try
                {
                    return driver.SwitchTo().Alert();
                }
                catch
                {
                    return null;
                }
            });
            alert?.SendKeys(text);
        }

        /// <summary>
        /// Check if alert is present
        /// </summary>
        public bool IsAlertPresent()
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
                wait.Until(d =>
                {
                    try
                    {
                        driver.SwitchTo().Alert();
                        return true;
                    }
                    catch
                    {
                        return false;
                    }
                });
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Private helper method to get the alert button element
        /// </summary>
        private IWebElement GetAlertButton()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(AlertButtonLocator));
        }

        /// <summary>
        /// Private helper method to get the confirm button element
        /// </summary>
        private IWebElement GetConfirmButton()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(ConfirmButtonLocator));
        }

        /// <summary>
        /// Private helper method to get the prompt button element
        /// </summary>
        private IWebElement GetPromptButton()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(PromptButtonLocator));
        }

        /// <summary>
        /// Private helper method to wait for page load
        /// </summary>
        private void WaitForPageLoad()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(AlertButtonLocator));
        }
    }
}
