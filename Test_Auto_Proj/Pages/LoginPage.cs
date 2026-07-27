using OpenQA.Selenium;
using Test_Auto_Proj.Utils;

namespace Test_Auto_Proj.Pages
{
    public class LoginPage : BasePage
    {
        // Temiz ve verimli Locator'lar (XPath yerine ID/CSS)
        private readonly By _usernameInput = By.Id("user-name");
        private readonly By _passwordInput = By.Id("password");
        private readonly By _loginButton = By.CssSelector("#login-button");
        private readonly By _errorMessage = By.CssSelector("[data-test='error']");

        public void Login(string username, string password)
        {
            LoggerHelper.Info($"Kullanıcı adı giriliyor: {username}");
            SendText(_usernameInput, username);
            SendText(_passwordInput, password);
            ClickElement(_loginButton);
            LoggerHelper.Info("Login butonuna tıklandı.");
        }

        public string GetErrorMessage()
        {
            return WaitForElement(_errorMessage).Text;
        }
    }
}
