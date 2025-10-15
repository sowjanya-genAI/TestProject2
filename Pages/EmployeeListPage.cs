using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TestProject2.Pages
{
    public class EmployeeListPage
    {
        private readonly IPage _page;
        public EmployeeListPage(IPage page)=>
            this._page = page;
        

        ILocator Benefits(string row) => _page.GetByRole(AriaRole.Row, new() { Name = row  }).GetByRole(AriaRole.Textbox, new() { Name = "Benefits" });

        ILocator Edit(string row) => _page.GetByRole(AriaRole.Row, new() { Name = row }).GetByRole(AriaRole.Link, new() { Name = "Edit" });

        ILocator DeleteUser(string row) => _page.GetByRole(AriaRole.Row, new() { Name = row }).GetByRole(AriaRole.Button, new() { Name = "Delete" });

        ILocator SearchName => _page.GetByRole(AriaRole.Textbox, new() { Name = "Search Name" });
        ILocator SearchBtn=> _page.GetByRole(AriaRole.Button, new() { Name = "Search" });
        ILocator btnCreateNew => _page.GetByRole(AriaRole.Link, new() { Name = "Create New" });

        public async Task CreateNewEmployeeBtnAsync() => await btnCreateNew.ClickAsync();
    }
}
