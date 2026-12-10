using NUnit.Framework;
using TestProject1.Base;
using TestProject1.Pages;
using TestProject1.Utilities;

namespace TestProject1.Tests
{
    [TestFixture(BrowserType.Chrome)]
    [TestFixture(BrowserType.Firefox)]
    [Parallelizable(ParallelScope.All)]
    public class ProductsTests : BaseTest
    {
        public ProductsTests(BrowserType browser) : base(browser) { }

        [Test]
        public void Add_Product_To_Cart()
        {
            Driver.Navigate().GoToUrl(TestConfig.BaseUrl);
            new LoginPage(Driver).Login(TestConfig.Username, TestConfig.Password);

            var productsPage = new ProductsPage(Driver);
            productsPage.AddBackpackToCart();

            Assert.That(productsPage.GetCartCount(), Is.EqualTo("1"));
        }
    }
}