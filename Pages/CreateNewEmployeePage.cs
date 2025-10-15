using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject2.Pages
{
    public class CreateNewEmployeePage
    {
        private readonly IPage _page;
        public CreateNewEmployeePage(IPage page)
        {
            this._page = page;
        }

        ILocator txtName => _page.GetByRole(AriaRole.Textbox, new() { Name = "Name" });

        ILocator txtSalary => _page.GetByRole(AriaRole.Textbox, new() { Name = "Salary" });

        ILocator txtdurationWorked => _page.GetByRole(AriaRole.Spinbutton, new() { Name = "DurationWorked" });

        ILocator Grade => _page.GetByRole(AriaRole.Combobox, new() { Name = "Grade" });
        ILocator txtEmail => _page.GetByRole(AriaRole.Textbox, new() { Name = "Email" });
        ILocator CreateBtn => _page.GetByRole(AriaRole.Button, new() { Name = "Create" });

        public async Task CreateNewAsync(string name, string salary,string durationWorked,string gradeOption,string email)
        {
            await txtName.ClearAndFillText(name);
            await txtSalary.ClearAndFillText(salary);
            await txtdurationWorked.ClearAndFillText(durationWorked);
            await Grade.SelectByText(gradeOption);
            await txtEmail.ClearAndFillText(email);
            await CreateBtn.ClickUsingEvaluate();
        }
    }
}
