using Microsoft.Playwright;
using TestProject2.Pages;

namespace TestProject2.Tests;
[TestFixture]
public class CreateNewTest
{
    private IPage _page;

    [SetUp]
    public async Task Setup()
    {
        var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        //var context = await browser.NewContextAsync();
        _page = await browser.NewPageAsync();
        await _page.GotoAsync("http://eaapp.somee.com");
    }

    [Test]
    public async Task CreateNewEmployeeTest()
    {
        HomePage homePage = new HomePage(_page);
        await homePage.ClickLoginBtnAsync();

        LoginPage loginPage = new LoginPage(_page);
        await loginPage.LoginAsync("admin", "password");

        await homePage.ClickEmployeeListBtnAsync();

        EmployeeListPage employeeListPage = new EmployeeListPage(_page);
        await employeeListPage.CreateNewEmployeeBtnAsync();

        CreateNewEmployeePage createNewEmployeePage = new CreateNewEmployeePage(_page);
        await createNewEmployeePage.CreateNewAsync("john", "3000", "9", "Senior", "johnson@eapp.com");
    }
}
