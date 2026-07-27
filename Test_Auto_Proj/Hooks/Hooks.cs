using Reqnroll;
using Test_Auto_Proj.Core;
using Test_Auto_Proj.Utils;

namespace Test_Auto_Proj.Hooks
{
    [Binding]
    public class Hooks
    {
        [BeforeScenario]
        public void BeforeScenario()
        {
            LoggerHelper.Info("---Test Scenario Started---");
        }

        [AfterScenario]
        public void AfterScenario()
        {
            LoggerHelper.Info("--- Test Scenario Completed. Closing Driver ---");
            DriverManager.Instance.QuitDriver();
        }
    }
}
