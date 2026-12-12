using OpenQA.Selenium;

namespace TestProject1.Locators
{
    public static class ProductsPageLocators
    {
        public static readonly By BackpackAddButton = By.Id("add-to-cart-sauce-labs-backpack");
        public static readonly By CartBadge = By.ClassName("shopping_cart_badge");
    }
}