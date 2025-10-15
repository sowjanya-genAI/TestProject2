using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject2.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        public LoginPage(IPage page)
        {
            this._page = page;
        }

         ILocator txtUserName => _page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" });

         ILocator txtPassword => _page.GetByRole(AriaRole.Textbox, new() { Name = "Password" });

         ILocator loginButton => _page.GetByRole(AriaRole.Button, new() { Name = "Log in" });

        public async Task<HomePage> LoginAsync(string username,string password)
        {
            await txtUserName.ClearAndFillText(username);
            await txtPassword.ClearAndFillText(password);
            await loginButton.ClickAsync();
            return new HomePage(_page);
        }
    }
}
