using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TestProject1.Locators;
using TestProject1.Utilities;

namespace TestProject1.Pages
{
    public class ProductsPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public ProductsPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TestConfig.WaitSeconds));
        }

        public void AddBackpackToCart()
        {
            wait.Until(d => d.FindElement(ProductsPageLocators.BackpackAddButton).Displayed);
            driver.FindElement(ProductsPageLocators.BackpackAddButton).Click();
        }

        public string GetCartCount()
        {
            wait.Until(d => d.FindElement(ProductsPageLocators.CartBadge).Displayed);
            return driver.FindElement(ProductsPageLocators.CartBadge).Text;
        }
    }
}