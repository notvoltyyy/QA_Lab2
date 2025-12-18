using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace Bank.Tests.PageObjects
{
    public class BankManagerPage
    {
        private readonly IWebDriver _driver;
        private readonly By _openAccountButton = By.CssSelector("button[ng-click='openAccount()']");
        private readonly By _customerDropdown = By.Id("userSelect");
        private readonly By _currencyDropdown = By.Id("currency");
        private readonly By _processButton = By.CssSelector("button[type='submit']");

        public BankManagerPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void ClickOpenAccount()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementToBeClickable(_openAccountButton)).Click();
            Thread.Sleep(2000);
        }

        public void SelectCustomer(string customerName)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var customerSelectElement = wait.Until(ExpectedConditions.ElementIsVisible(_customerDropdown));
            var customerSelect = new SelectElement(customerSelectElement);
            customerSelect.SelectByText(customerName);
        }

        public void SelectCurrency(string currency)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var currencySelectElement = wait.Until(ExpectedConditions.ElementIsVisible(_currencyDropdown));
            var currencySelect = new SelectElement(currencySelectElement);
            currencySelect.SelectByText(currency);
        }

        public void ClickProcess()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementToBeClickable(_processButton)).Click();
            Thread.Sleep(2000);
        }

        public string? GetAlertText()
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                wait.Until(ExpectedConditions.AlertIsPresent());
                return _driver.SwitchTo().Alert().Text;
            }
            catch (NoAlertPresentException)
            {
                return null;
            }
        }
    }
}
