using Microsoft.Playwright;
using NUnit.Framework;
using Talk2Test.E2E.Pages;
using Talk2Test.E2E.Support;

namespace Talk2Test.E2E.Tests;

[TestFixture]
[Category("Authentication")]
public class LoginTests : TestBase
{
    [Test]
    [Description("A user with valid credentials lands on the dashboard.")]
    public async Task ValidCredentials_RedirectsToDashboard()
    {
        var login = new LoginPage(Page, Settings);
        await login.GotoAsync();
        await login.LoginAsync(Settings.UserEmail, Settings.UserPassword);

        var dashboard = new DashboardPage(Page, Settings);
        await Expect(dashboard.Heading).ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/dashboard"));
    }

    [Test]
    [Description("Wrong password shows an inline error and stays on /login.")]
    public async Task InvalidPassword_ShowsError()
    {
        var login = new LoginPage(Page, Settings);
        await login.GotoAsync();
        await login.LoginAsync(Settings.UserEmail, "definitely-wrong-password");

        await Expect(login.Error).ToBeVisibleAsync();
        await Expect(login.Error).ToContainTextAsync("Invalid email or password");
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/login"));
    }

    [Test]
    [Description("Submitting an empty form surfaces required-field validation.")]
    public async Task EmptyForm_ShowsValidation()
    {
        var login = new LoginPage(Page, Settings);
        await login.GotoAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();

        await Expect(Page.GetByText("Email is required")).ToBeVisibleAsync();
    }
}
