using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TestProject1.Utilities;

namespace TestProject1.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By userName = By.Id("user-name");
        private readonly By password = By.Id("password");
        private readonly By loginButton = By.Id("login-button");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TestConfig.WaitSeconds));
        }

        public void Login(string user, string pass)
        {
            wait.Until(d => d.FindElement(userName).Displayed);
            driver.FindElement(userName).SendKeys(user);
            driver.FindElement(password).SendKeys(pass);
            driver.FindElement(loginButton).Click();
        }
    }
}