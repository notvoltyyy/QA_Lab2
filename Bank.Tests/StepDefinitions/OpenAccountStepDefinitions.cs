using Bank.Tests.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using System.IO;

namespace Bank.Tests.StepDefinitions
{
    [Binding]
    public class OpenAccountStepDefinitions
    {
        private IWebDriver? _driver;
        private LoginPage? _loginPage;
        private BankManagerPage? _bankManagerPage;

        [BeforeScenario]
        public void BeforeScenario()
        {
            new DriverManager().SetUpDriver(new ChromeConfig());
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddArgument("--no-sandbox");
            chromeOptions.AddArgument("--disable-dev-shm-usage");
            chromeOptions.AddArgument($"--user-data-dir={Path.GetTempPath()}{Path.GetRandomFileName()}");
            _driver = new ChromeDriver(chromeOptions);
            _loginPage = new LoginPage(_driver);
            _bankManagerPage = new BankManagerPage(_driver);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            _driver?.Quit();
        }

        [Given(@"I am on the bank manager login page")]
        public void GivenIAmOnTheBankManagerLoginPage()
        {
            _loginPage?.GoToPage();
        }

        [When(@"I log in as a bank manager")]
        public void WhenILogInAsABankManager()
        {
            _loginPage?.ClickBankManagerLogin();
        }

        [When(@"I navigate to the ""Open Account"" page")]
        public void WhenINavigateToTheOpenAccountPage()
        {
            _bankManagerPage?.ClickOpenAccount();
        }

        [When(@"I select the customer ""(.*)""")]
        public void WhenISelectTheCustomer(string customerName)
        {
            _bankManagerPage?.SelectCustomer(customerName);
        }

        [When(@"I select the currency ""(.*)""")]
        public void WhenISelectTheCurrency(string currency)
        {
            _bankManagerPage?.SelectCurrency(currency);
        }

        [When(@"I click the ""Process"" button")]
        public void WhenIClickTheProcessButton()
        {
            _bankManagerPage?.ClickProcess();
        }

        [Then(@"I should see a success message containing ""(.*)""")]
        public void ThenIShouldSeeASuccessMessageContaining(string expectedMessage)
        {
            var alertText = _bankManagerPage?.GetAlertText();
            Assert.IsTrue(alertText?.Contains(expectedMessage));
        }
    }
}
