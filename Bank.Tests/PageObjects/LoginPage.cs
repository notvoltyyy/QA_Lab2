using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace Bank.Tests.PageObjects
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private readonly By _bankManagerLoginButton = By.CssSelector("button[ng-click='manager()']");

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void GoToPage()
        {
            _driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");
        }

        public void ClickBankManagerLogin()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementToBeClickable(_bankManagerLoginButton)).Click();
            Thread.Sleep(2000);
        }
    }
}
