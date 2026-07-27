using log4net;
using log4net.Config;
using System.IO;

namespace Test_Auto_Proj.Utils
{
    public static class LoggerHelper
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(LoggerHelper));
        private static bool _isInitialized = false;

        public static void Initialize()
        {
            if (!_isInitialized)
            {
                var logRepository = LogManager.GetRepository(System.Reflection.Assembly.GetEntryAssembly() ?? typeof(LoggerHelper).Assembly);
                XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
                _isInitialized = true;
            }
        }

        public static void Info(string message) { Initialize(); _log.Info(message); }
        public static void Error(string message) { Initialize(); _log.Error(message); }
        public static void Warn(string message) { Initialize(); _log.Warn(message); }
    }
}
