using OpenQA.Selenium;

namespace TestProject1.Locators
{
    public static class LoginPageLocators
    {
        public static readonly By UserName = By.Id("user-name");
        public static readonly By Password = By.Id("password");
        public static readonly By LoginButton = By.Id("login-button");
    }
}