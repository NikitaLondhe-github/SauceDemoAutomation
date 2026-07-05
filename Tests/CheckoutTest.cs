using NUnit.Framework;
using SauceDemoAutomation.Base;
using SauceDemoAutomation.Pages;
using SauceDemoAutomation.Utilities;

namespace SauceDemoAutomation.Tests
{
    public class CheckoutTest : BaseTest
    {
        [Test]
        public async Task Checkout()
        {


            LoginPage loginPage = new LoginPage(page);
            ProductPage productPage = new ProductPage(page);
            CartPage cartPage = new CartPage(page);
            CheckoutPage checkoutPage = new CheckoutPage(page);


            await loginPage.Login(configReader.GetProperty("Username"), configReader.GetProperty("Password"));

            await productPage.AddTwoProducts();

            Assert.That(await productPage.GetCartCount(), Is.EqualTo("2"));

            await productPage.RemoveProduct();

            Assert.That(await productPage.GetCartCount(), Is.EqualTo("1"));

            await productPage.OpenCart();

            Assert.That(await cartPage.GetProductName(), Is.EqualTo("Sauce Labs Bike Light"));

            await cartPage.Checkout();

            await checkoutPage.EnterDetails(
                configReader.GetProperty("FirstName"),
                configReader.GetProperty("LastName"),
                configReader.GetProperty("PostalCode")
            );

            await checkoutPage.ClickContinue();

            Assert.That(await checkoutPage.GetProductName(), Is.EqualTo("Sauce Labs Bike Light"));

            await checkoutPage.ClickFinish();

            Assert.That(await checkoutPage.GetConfirmationMessage(), Is.EqualTo("Thank you for your order!"));
        }
    }
}