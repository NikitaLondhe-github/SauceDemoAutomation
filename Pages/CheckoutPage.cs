using Microsoft.Playwright;

namespace SauceDemoAutomation.Pages
{
    public class CheckoutPage
    {
        private readonly IPage page;

        public CheckoutPage(IPage page)
        {
            this.page = page;
        }


        private readonly string firstName = "#first-name";
        private readonly string lastName = "#last-name";
        private readonly string postalCode = "#postal-code";
        private readonly string continueButton = "#continue";
        private readonly string productName = ".inventory_item_name";
        private readonly string finishButton = "#finish";
        private readonly string confirmationMessage = ".complete-header";


        public async Task EnterDetails(string fName, string lName, string zipCode)
        {
            await page.FillAsync(firstName, fName);
            await page.FillAsync(lastName, lName);
            await page.FillAsync(postalCode, zipCode);
        }

        public async Task ClickContinue()
        {
            await page.ClickAsync(continueButton);
        }

        public async Task<string> GetProductName()
        {
            return await page.Locator(productName).TextContentAsync() ?? "";
        }

        public async Task ClickFinish()
        {
            await page.ClickAsync(finishButton);
        }

        public async Task<string> GetConfirmationMessage()
        {
            return await page.Locator(confirmationMessage).TextContentAsync() ?? "";
        }
    }
}