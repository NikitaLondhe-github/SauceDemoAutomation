using Microsoft.Playwright;

namespace SauceDemoAutomation.Pages
{
    public class ProductPage
    {
        private readonly IPage page;

        public ProductPage(IPage page)
        {
            this.page = page;
        }


        private readonly string addBackpack = "#add-to-cart-sauce-labs-backpack";
        private readonly string addBikeLight = "#add-to-cart-sauce-labs-bike-light";
        private readonly string removeBackpack = "#remove-sauce-labs-backpack";
        private readonly string cartBadge = ".shopping_cart_badge";
        private readonly string cartIcon = ".shopping_cart_link";


        public async Task AddTwoProducts()
        {
            await page.ClickAsync(addBackpack);
            await page.ClickAsync(addBikeLight);
        }

        public async Task<string> GetCartCount()
        {
            return await page.Locator(cartBadge).TextContentAsync() ?? "";
        }

        public async Task RemoveProduct()
        {
            await page.ClickAsync(removeBackpack);
        }

        public async Task OpenCart()
        {
            await page.ClickAsync(cartIcon);
        }
    }
}