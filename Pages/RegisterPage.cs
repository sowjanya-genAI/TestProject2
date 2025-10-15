using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TestProject2.Pages;
public class RegisterPAge
{
    private readonly IPage _page;
    public RegisterPAge(IPage page)
    {
        this._page = page;
    }

    ILocator txtUserName => _page.GetByRole(AriaRole.Link, new() { Name = "UserName" });

    ILocator txtPassword => _page.GetByRole(AriaRole.Textbox, new() { Name = "Password" });
    ILocator txtConfirmPassword => _page.GetByRole(AriaRole.Textbox, new() { Name = "Confirm password" });

    ILocator txtEmail => _page.GetByRole(AriaRole.Textbox, new() { Name = "Email" });

    ILocator btnRegister => _page.GetByRole(AriaRole.Button, new() { Name = "Register" });

    public async void LoginAsync(string username, string password, string confirmPwd, string email)
    {
        await txtUserName.FillAsync(username);
        await txtPassword.FillAsync(password);
        await txtConfirmPassword.FillAsync(confirmPwd);
        await txtEmail.FillAsync(email);
        await btnRegister.ClickAsync();
    }
}
