using NUnit.Framework;
using TestProject1.Base;
using TestProject1.Pages;
using TestProject1.Utilities;

namespace TestProject1.Tests
{
    [TestFixture(BrowserType.Chrome)]
    [TestFixture(BrowserType.Firefox)]
    [Parallelizable(ParallelScope.All)]
    public class LoginTests : BaseTest
    {
        public LoginTests(BrowserType browser) : base(browser) { }

        [Test]
        public void Verify_Login()
        {
            Driver.Navigate().GoToUrl(TestConfig.BaseUrl);
            new LoginPage(Driver).Login(TestConfig.Username, TestConfig.Password);
            Assert.That(Driver.Url, Does.Contain("inventory"));
        }
    }
}