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

        public void NavigateToPage()
        {
            driver.Navigate().GoToUrl(PageUrl);
            WaitForPageLoad();
        }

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

        public bool IsAlertButtonDisplayed()
        {
            return GetAlertButton().Displayed;
        }


        public bool IsConfirmButtonDisplayed()
        {
            return GetConfirmButton().Displayed;
        }

        public bool IsPromptButtonDisplayed()
        {
            return GetPromptButton().Displayed;
        }

        public void ClickAlertButton()
        {
            GetAlertButton().Click();
        }

        public void ClickConfirmButton()
        {
            GetConfirmButton().Click();
        }

        public void ClickPromptButton()
        {
            GetPromptButton().Click();
        }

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
