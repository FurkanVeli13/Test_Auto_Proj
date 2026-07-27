using OpenQA.Selenium;

namespace Test_Auto_Proj.Core
{
    public sealed class DriverManager
    {
        private static DriverManager? _instance;
        private static readonly object _lock = new();
        private IWebDriver? _driver;

        private DriverManager() { }

        public static DriverManager Instance
        {
            get
            {
                lock (_lock)
                {
                    _instance ??= new DriverManager();
                    return _instance;
                }
            }
        }

        public IWebDriver GetDriver(BrowserType browserType = BrowserType.Chrome)
        {
            if (_driver == null)
            {
                _driver = DriverFactory.CreateDriver(browserType);
                _driver.Manage().Window.Maximize();
            }
            return _driver;
        }

        public void QuitDriver()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
    }
}
