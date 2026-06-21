using Microsoft.Playwright;
using NUnit.Framework;
using Talk2Test.E2E.Pages;
using Talk2Test.E2E.Support;

namespace Talk2Test.E2E.Tests;

[TestFixture]
[Category("Dashboard")]
public class DashboardTests : TestBase
{
    [SetUp]
    public async Task LogIn()
    {
        await LoginAsync();
    }

    [Test]
    [Description("The dashboard greets the signed-in user and exposes core actions.")]
    public async Task Dashboard_ShowsCoreActions()
    {
        var dashboard = new DashboardPage(Page, Settings);
        await dashboard.GotoAsync();

        await Expect(dashboard.Heading).ToBeVisibleAsync();
        await Expect(dashboard.NewProjectButton).ToBeEnabledAsync();
    }

    [Test]
    [Description("Clicking 'New project' opens the create-project dialog.")]
    public async Task NewProject_OpensDialog()
    {
        var dashboard = new DashboardPage(Page, Settings);
        await dashboard.GotoAsync();
        await dashboard.NewProjectButton.ClickAsync();

        var dialog = Page.GetByRole(AriaRole.Dialog);
        await Expect(dialog).ToBeVisibleAsync();
        await Expect(dialog.GetByRole(AriaRole.Heading, new() { Name = "Create project" }))
            .ToBeVisibleAsync();
    }

    [Test]
    [Description("Signing out returns the user to the login screen.")]
    public async Task SignOut_ReturnsToLogin()
    {
        var dashboard = new DashboardPage(Page, Settings);
        await dashboard.GotoAsync();
        await dashboard.SignOutAsync();

        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/login"));
    }
}
