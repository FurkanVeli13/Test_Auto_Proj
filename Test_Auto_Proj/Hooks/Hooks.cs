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
            LoggerHelper.Info("--- Test Senaryosu Başlıyor ---");
        }

        [AfterScenario]
        public void AfterScenario()
        {
            LoggerHelper.Info("--- Test Senaryosu Tamamlandı. Driver Kapatılıyor ---");
            DriverManager.Instance.QuitDriver();
        }
    }
}
