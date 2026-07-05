using Microsoft.Playwright;

namespace SauceDemoAutomation.Pages
{
    public class LoginPage
    {
        private readonly IPage page;

        public LoginPage(IPage page)
        {
            this.page = page;
        }

        private readonly string username = "#user-name";
        private readonly string password = "#password";
        private readonly string loginButton = "#login-button";

        public async Task Login(string userName, string passWord)
        {
            await page.FillAsync(username, userName);
            await page.FillAsync(password, passWord);
            await page.ClickAsync(loginButton);
        }
    }
}