using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using TestProject1.Utilities;

namespace TestProject1.Base
{
    public abstract class BaseTest
    {
        private readonly BrowserType _browser;

        protected IWebDriver Driver => DriverFactory.GetDriver();

        protected BaseTest(BrowserType browser)
        {
            _browser = browser;
        }

        [SetUp]
        public void Setup()
        {
            DriverFactory.InitDriver(_browser);
            ReportManager.CreateTest($"{TestContext.CurrentContext.Test.Name} [{_browser}]");
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                var result = TestContext.CurrentContext.Result;
                if (result.Outcome.Status == TestStatus.Failed)
                {
                    var base64 = ((ITakesScreenshot)Driver).GetScreenshot().AsBase64EncodedString;
                    ReportManager.Fail(result.Message ?? "Test failed", base64);
                }
                else
                {
                    ReportManager.Pass();
                }
            }
            finally
            {
                DriverFactory.QuitDriver();
            }
        }
    }
}