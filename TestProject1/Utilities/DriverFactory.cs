using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace TestProject1.Utilities
{
    public static class DriverFactory
    {
        private static readonly ThreadLocal<IWebDriver?> driver = new();

        public static IWebDriver GetDriver() =>
            driver.Value ?? throw new InvalidOperationException("Driver not initialised for this thread.");

        public static void InitDriver(BrowserType browser)
        {
            bool headless = Environment.GetEnvironmentVariable("HEADLESS") == "true";

            IWebDriver instance = browser switch
            {
                BrowserType.Chrome => CreateChrome(headless),
                BrowserType.Firefox => CreateFirefox(headless),
                _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, null)
            };

            if (headless)
                instance.Manage().Window.Size = new System.Drawing.Size(1920, 1080);
            else
                instance.Manage().Window.Maximize();

            driver.Value = instance;
        }

        public static void QuitDriver()
        {
            driver.Value?.Quit();
            driver.Value?.Dispose();
            driver.Value = null;
        }

        private static IWebDriver CreateChrome(bool headless)
        {
            var options = new ChromeOptions();
            if (headless)
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
            }
            return new ChromeDriver(options);
        }

        private static IWebDriver CreateFirefox(bool headless)
        {
            var options = new FirefoxOptions();
            if (headless) options.AddArgument("-headless");
            return new FirefoxDriver(options);
        }
    }
}