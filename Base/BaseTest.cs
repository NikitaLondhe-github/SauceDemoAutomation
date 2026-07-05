using Microsoft.Playwright;
using NUnit.Framework;
using SauceDemoAutomation.Utilities;

namespace SauceDemoAutomation.Base
{
    public class BaseTest
    {
        protected IPlaywright playwright;
        protected IBrowser browser;
        protected IPage page;
        protected ConfigReader configReader;

        [SetUp]
        public async Task SetUp()
        {
            configReader = new ConfigReader();

            playwright = await Playwright.CreateAsync();

            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });

            page = await browser.NewPageAsync();

            await page.GotoAsync(configReader.GetProperty("BaseUrl"));
        }

        [TearDown]
        public async Task TearDown()
        {
            await browser.CloseAsync();
            playwright.Dispose();
        }
    }
}