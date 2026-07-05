using Microsoft.Playwright;

namespace SauceDemoAutomation.Pages
{
    public class CartPage
    {
        private readonly IPage page;

        public CartPage(IPage page)
        {
            this.page = page;
        }

        private readonly string productName = ".inventory_item_name";
        private readonly string checkoutButton = "#checkout";


        public async Task<string> GetProductName()
        {
            return await page.Locator(productName).TextContentAsync() ?? "";
        }

        public async Task Checkout()
        {
            await page.ClickAsync(checkoutButton);
        }
    }
}