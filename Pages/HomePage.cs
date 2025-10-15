using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject2.Pages
{
    public class HomePage
    {
        private readonly IPage _page;
        public HomePage(IPage page)
        {
            this._page = page;
        }


        ILocator visitNow => _page.GetByRole(AriaRole.Link, new() { Name = "Visit now »" });

        ILocator Udemy => _page.GetByRole(AriaRole.Link, new() { Name = "Udemy" });

        ILocator YouTube => _page.GetByRole(AriaRole.Link, new() { Name = "YouTube" });

        ILocator login => _page.GetByRole(AriaRole.Link, new() { Name = "Login" });

        ILocator About => _page.GetByRole(AriaRole.Link, new() { Name = "About" });

        ILocator employeeList => _page.GetByRole(AriaRole.Link, new() { Name = "Employee List" });
        ILocator EmployeeDetails => _page.GetByRole(AriaRole.Link, new() { Name = "Employee Details" });

        ILocator ManageUsers => _page.GetByRole(AriaRole.Link, new() { Name = "Manage Users" });

        ILocator LogOff => _page.GetByRole(AriaRole.Link, new() { Name = "Log off" });

        public async Task ClickLoginBtnAsync() => await login.Click();
        public async Task ClickEmployeeListBtnAsync() => await employeeList.Click();
    }
}
