using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Serilog;

namespace ABNLookupAutomation.Utilities
{
    public static class ReportManager
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _test;
        private static readonly object _lock = new object();

        static ReportManager()
        {
            InitializeReporting();
            InitializeLogging();
        }

        private static void InitializeReporting()
        {
            var reportsPath = TestConfiguration.ReportsPath;
            Directory.CreateDirectory(reportsPath);

            var htmlReporter = new ExtentSparkReporter(Path.Combine(reportsPath, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html"));
            
            htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;
            htmlReporter.Config.DocumentTitle = "ABN Lookup Automation Test Report";
            htmlReporter.Config.ReportName = "ABN Lookup UI Automation Results";

            _extent = new ExtentReports();
            _extent.AttachReporter(htmlReporter);
            
            _extent.AddSystemInfo("Environment", "Test");
            _extent.AddSystemInfo("User", Environment.UserName);
            _extent.AddSystemInfo("Machine", Environment.MachineName);
            _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            _extent.AddSystemInfo(".NET Version", Environment.Version.ToString());
        }

        private static void InitializeLogging()
        {
            var logsPath = Path.Combine(TestConfiguration.ReportsPath, "Logs");
            Directory.CreateDirectory(logsPath);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File(Path.Combine(logsPath, $"test_log_{DateTime.Now:yyyyMMdd}.txt"),
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }

        public static void StartTest(string testName)
        {
            lock (_lock)
            {
                _test = _extent?.CreateTest(testName);
                Log.Information($"Starting test: {testName}");
            }
        }

        public static void EndTest()
        {
            lock (_lock)
            {
                Log.Information($"Ending test: {_test?.Model.Name}");
            }
        }

        public static void LogPass(string message)
        {
            lock (_lock)
            {
                _test?.Pass(message);
                Log.Information($"PASS: {message}");
            }
        }

        public static void LogFail(string message)
        {
            lock (_lock)
            {
                _test?.Fail(message);
                Log.Error($"FAIL: {message}");
            }
        }

        public static void LogInfo(string message)
        {
            lock (_lock)
            {
                _test?.Info(message);
                Log.Information($"INFO: {message}");
            }
        }

        public static void LogWarning(string message)
        {
            lock (_lock)
            {
                _test?.Warning(message);
                Log.Warning($"WARNING: {message}");
            }
        }

        public static void AddScreenshot(string screenshotPath)
        {
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                {
                    _test?.AddScreenCaptureFromPath(screenshotPath);
                    Log.Information($"Screenshot added: {screenshotPath}");
                }
            }
        }

        public static void FlushReports()
        {
            lock (_lock)
            {
                _extent?.Flush();
                Log.CloseAndFlush();
            }
        }
    }
}