using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Text.RegularExpressions;

namespace TestProject2
{
    public class UnitTests 
    {

        [Test]
        public async Task Test1()
        {
            using var playwright = await Playwright.CreateAsync();

            var browsersettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
                TracesDir= "C:\\Users\\sr109777\\source\\repos\\TestProject2"
            };

            await using var browser=await playwright.Chromium.LaunchAsync(browsersettings);
            var context = await browser.NewContextAsync();
            await context.Tracing.StartAsync(new()
            {
                Title = "EA App Tracer",
                Screenshots = true,
                Snapshots = true,
                Sources = true,
            });
            var page = await context.NewPageAsync();
            await page.GotoAsync("http://eaapp.somee.com");
            await page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" }).FillAsync("admin");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("password");
            await page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Log off" }).ClickAsync();

            await context.Tracing.StopAsync(new()
            {
                Path = "C:\\Users\\sr109777\\source\\repos\\TestProject2\\trace.zip"
            });
        }

        [Test]
        public async Task LocatorsTest()
        {
            using var playwright = await Playwright.CreateAsync();

            var browsersettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
            };

            await using var browser = await playwright.Chromium.LaunchAsync(browsersettings);
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("http://eaapp.somee.com");
            await page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" }).FillAsync("admin");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("password");
            await page.GetByRole(AriaRole.Link, new() { Name = "Employee List" }).ClickAsync();
            //way-1
            //await page.Locator("//td[contains(text(),'Ramesh')]//following-sibling::td/a[text()='Edit']").ClickAsync();
            //await page.Locator("//tr[td[contains(text(),'Ramesh')]]//a[text()='Edit']").ClickAsync();

            //way-2
            //await page.GetByRole(AriaRole.Row, new() { Name = "Ramesh" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();

            //way-3
            //await page.GetByRole(AriaRole.Row, new() { Name = "Ramesh" }).Last.GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();

            //way-4
            //await page.GetByRole(AriaRole.Row, new() { Name = "Ramesh" }).Filter(new() { HasText="5000"}).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();

            //way-5
            //await page.GetByRole(AriaRole.Row, new() { Name = "Ramesh" }).Filter(new() { Has=page.GetByText("5000") }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();

            //way-6
            //await page.GetByRole(AriaRole.Row, new() { Name = "Ramesh" }).And(page.GetByRole(AriaRole.Row,new(){Name="5000"})).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();

            //way-7
            await page.GetByRole(AriaRole.Row, new() { Name = "Ramesh" }).Or(page.GetByRole(AriaRole.Row, new() { Name = "5000" })).First.GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();

        }

        [Test]
        public async Task SwitchToWindowAsyncTest()
        {
            using var playwright = await Playwright.CreateAsync();

            var browsersettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
            };

            await using var browser = await playwright.Chromium.LaunchAsync(browsersettings);
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://executeautomation.com");

            var page1 = await page.RunAndWaitForPopupAsync(async () =>
            {
                await page.GetByRole(AriaRole.Link, new() { Name = "Start First Course" }).First.ClickAsync();
            });
            await page.BringToFrontAsync();
            await page.GetByRole(AriaRole.Heading, new() { Name = "New to AI Testing" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "AI Courses" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "All Courses Browse AI courses" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Home" }).ClickAsync();
            await page.Locator("div").Filter(new() { HasTextRegex = new Regex("^Enterprise AI systems$") }).ClickAsync();
            await page.GetByText("DeepEval framework mastery").ClickAsync();

        }


        [Test]
        public async Task IFrameAsyncTest()
        {
            using var playwright = await Playwright.CreateAsync();

            var browsersettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
            };

            await using var browser = await playwright.Chromium.LaunchAsync(browsersettings);
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://practice-automation.com/",new() {WaitUntil=WaitUntilState.DOMContentLoaded });

            await page.GetByRole(AriaRole.Link, new() { Name = "Iframes" }).WaitForAsync(new() { State=WaitForSelectorState.Visible});
            await page.Locator("iframe[name=\"top-iframe\"]").ContentFrame.GetByText("GET STARTED").ClickAsync();
            await page.Locator("iframe[name=\"top-iframe\"]").ContentFrame.GetByText("PlaywrightDocsAPINode.jsNode.").ClickAsync();
            await page.Locator("iframe[name=\"top-iframe\"]").ContentFrame.GetByRole(AriaRole.Heading, new() { Name = "AmbassadorsDirect link to" }).ClickAsync();
            await page.Locator("iframe[name=\"bottom-iframe\"]").ContentFrame.GetByRole(AriaRole.Link, new() { Name = "Downloads" }).ClickAsync();
            await page.Locator("iframe[name=\"bottom-iframe\"]").ContentFrame.GetByRole(AriaRole.Img, new() { Name = ".NET/Csharp" }).ClickAsync();

        }

        [Test]
        public async Task LocatorChangeURLTest()
        {
            using var playwright = await Playwright.CreateAsync();

            var browsersettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
            };

            await using var browser = await playwright.Chromium.LaunchAsync(browsersettings);
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("http://eaapp.somee.com");
            await page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
 
            await page.WaitForURLAsync(url=>url.Contains("/Account/Login"));

            //await page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" }).FillAsync("admin");

            var usernameTextElement= page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" });
            await CustomUtilities.FillText(usernameTextElement, "admin");


            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("password");
        }
        }
    }