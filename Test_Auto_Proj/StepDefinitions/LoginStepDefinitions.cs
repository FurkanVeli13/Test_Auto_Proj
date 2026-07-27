using FluentAssertions;
using Reqnroll;
using Test_Auto_Proj.Core;
using Test_Auto_Proj.Pages;
using Test_Auto_Proj.Utils;

namespace Test_Auto_Proj.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private readonly LoginPage _loginPage = new();

        [Given(@"I navigate to the login page")]
        public void GivenINavigateToTheLoginPage()
        {
            var driver = DriverManager.Instance.GetDriver();
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            LoggerHelper.Info("SauceDemo mainpage opened.");
        }

        [When(@"I login with username ""(.*)"" and password ""(.*)""")]
        public void WhenILoginWithUsernameAndPassword(string username, string password)
        {
            _loginPage.Login(username, password);
        }

        [Then(@"I should be redirected to the inventory page")]
        public void ThenIShouldBeRedirectedToTheInventoryPage()
        {
            DriverManager.Instance.GetDriver().Url.Should().Contain("inventory.html");
            LoggerHelper.Info("Inventory page opened successfully.");
        }

        [Then(@"I should see an error message containing ""(.*)""")]
        public void ThenIShouldSeeAnErrorMessageContaining(string expectedText)
        {
            var errorText = _loginPage.GetErrorMessage();
            errorText.Should().Contain(expectedText);
            LoggerHelper.Info($"Error message verified: {errorText}");
        }
    }
}
