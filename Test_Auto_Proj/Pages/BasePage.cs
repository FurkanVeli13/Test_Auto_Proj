using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using Test_Auto_Proj.Core;

namespace Test_Auto_Proj.Pages
{
    public class BasePage
    {
        protected IWebDriver Driver;
        protected WebDriverWait Wait;

        public BasePage()
        {
            Driver = DriverManager.Instance.GetDriver();
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        }

        protected IWebElement WaitForElement(By locator)
        {
            return Wait.Until(d => d.FindElement(locator));
        }

        protected void ClickElement(By locator)
        {
            WaitForElement(locator).Click();
        }

        protected void SendText(By locator, string text)
        {
            var element = WaitForElement(locator);
            element.Clear();
            element.SendKeys(text);
        }
    }
}
