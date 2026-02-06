using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Pages
{
    public class SampleAppPage
    {
        private IWebDriver driver;
        private const string PageUrl = "https://uitestingplayground.com/sampleapp";

        // Locators
        private By UsernameInputLocator = By.Id("username");
        private By PasswordInputLocator = By.Id("password");
        private By LoginButtonLocator = By.Id("login");
        private By WelcomeMessageLocator = By.Id("loginstatus");

        public SampleAppPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        /// <summary>
        /// Navigate to the Sample App page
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
                wait.Until(d => d.FindElement(UsernameInputLocator));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if username input field is displayed
        /// </summary>
        public bool IsUsernameInputDisplayed()
        {
            return GetUsernameInput().Displayed;
        }

        /// <summary>
        /// Check if password input field is displayed
        /// </summary>
        public bool IsPasswordInputDisplayed()
        {
            return GetPasswordInput().Displayed;
        }

        /// <summary>
        /// Check if login button is displayed
        /// </summary>
        public bool IsLoginButtonDisplayed()
        {
            return GetLoginButton().Displayed;
        }

        /// <summary>
        /// Enter username into the username field
        /// </summary>
        public void EnterUsername(string username)
        {
            IWebElement usernameField = GetUsernameInput();
            usernameField.Clear();
            usernameField.SendKeys(username);
        }

        /// <summary>
        /// Enter password into the password field
        /// </summary>
        public void EnterPassword(string password)
        {
            IWebElement passwordField = GetPasswordInput();
            passwordField.Clear();
            passwordField.SendKeys(password);
        }

        /// <summary>
        /// Click the login button
        /// </summary>
        public void ClickLoginButton()
        {
            GetLoginButton().Click();
        }

        /// <summary>
        /// Get the welcome message text
        /// </summary>
        public string GetWelcomeMessage()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(WelcomeMessageLocator).Displayed);
            return GetWelcomeMessageElement().Text;
        }

        /// <summary>
        /// Check if welcome message is displayed
        /// </summary>
        public bool IsWelcomeMessageDisplayed()
        {
            try
            {
                return GetWelcomeMessageElement().Displayed;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if invalid credentials message is displayed
        /// </summary>
        public bool IsInvalidCredentialsMessageDisplayed()
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                IWebElement messageElement = wait.Until(d => d.FindElement(WelcomeMessageLocator));
                return messageElement.Displayed && messageElement.Text.Contains("Invalid username/password");
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Private helper method to get the username input element
        /// </summary>
        private IWebElement GetUsernameInput()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(UsernameInputLocator));
        }

        /// <summary>
        /// Private helper method to get the password input element
        /// </summary>
        private IWebElement GetPasswordInput()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(PasswordInputLocator));
        }

        /// <summary>
        /// Private helper method to get the login button element
        /// </summary>
        private IWebElement GetLoginButton()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(LoginButtonLocator));
        }

        /// <summary>
        /// Private helper method to get the welcome message element
        /// </summary>
        private IWebElement GetWelcomeMessageElement()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => d.FindElement(WelcomeMessageLocator));
        }

        /// <summary>
        /// Private helper method to wait for page load
        /// </summary>
        private void WaitForPageLoad()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(UsernameInputLocator));
        }
    }
}
