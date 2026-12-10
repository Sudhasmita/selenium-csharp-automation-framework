using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

// file:///C:/Users/hp/source/repos/TestProject1/TestProject1/bin/Debug/net8.0/Reports/TestReport.html

namespace TestProject1.Utilities
{
    public static class ReportManager
    {
        private static readonly object _lock = new();

        // ReportPath must be declared BEFORE _extent (static initialisers run top to bottom)
        public static readonly string ReportPath =
            Path.Combine(AppContext.BaseDirectory, "Reports", "TestReport.html");

        private static readonly ExtentReports _extent = Create();
        private static readonly ThreadLocal<ExtentTest?> _test = new();

        private static ExtentReports Create()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath)!);
            var extent = new ExtentReports();
            extent.AttachReporter(new ExtentSparkReporter(ReportPath));
            return extent;
        }

        public static void CreateTest(string name)
        {
            lock (_lock) { _test.Value = _extent.CreateTest(name); }
        }

        public static void Pass()
        {
            lock (_lock) { _test.Value?.Pass("Test passed"); _extent.Flush(); }
        }

        public static void Fail(string message)
        {
            lock (_lock) { _test.Value?.Fail(message); _extent.Flush(); }
        }

        public static void Fail(string message, string base64Screenshot)
        {
            lock (_lock)
            {
                _test.Value?.Fail(message,
                    MediaEntityBuilder.CreateScreenCaptureFromBase64String(base64Screenshot).Build());
                _extent.Flush();
            }
        }

        public static void Flush()
        {
            lock (_lock) { _extent.Flush(); }
        }
    }
}