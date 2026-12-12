using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TestProject1.Locators;
using TestProject1.Utilities;

namespace TestProject1.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TestConfig.WaitSeconds));
        }

        public void Login(string user, string pass)
        {
            wait.Until(d => d.FindElement(LoginPageLocators.UserName).Displayed);
            driver.FindElement(LoginPageLocators.UserName).SendKeys(user);
            driver.FindElement(LoginPageLocators.Password).SendKeys(pass);
            driver.FindElement(LoginPageLocators.LoginButton).Click();
        }
    }
}