using OpenQA.Selenium;
using TestProject1.Utilities;
using OpenQA.Selenium.Support.UI;

namespace TestProject1.Pages
{
    public class ProductsPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By backpackAddButton = By.Id("add-to-cart-sauce-labs-backpack");
        private readonly By cartBadge = By.ClassName("shopping_cart_badge");

        public ProductsPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TestConfig.WaitSeconds));
        }

        public void AddBackpackToCart()
        {
            wait.Until(d => d.FindElement(backpackAddButton).Displayed);
            driver.FindElement(backpackAddButton).Click();
        }

        public string GetCartCount()
        {
            wait.Until(d => d.FindElement(cartBadge).Displayed);
            return driver.FindElement(cartBadge).Text;
        }
    }
}