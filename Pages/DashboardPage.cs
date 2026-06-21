using Microsoft.Playwright;
using Talk2Test.E2E.Support;

namespace Talk2Test.E2E.Pages;

/// <summary>Page object for the authenticated dashboard.</summary>
public sealed class DashboardPage
{
    private readonly IPage _page;
    private readonly TestSettings _settings;

    public ILocator Heading => _page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" });
    public ILocator UserMenu => _page.GetByRole(AriaRole.Button, new() { Name = "Account menu" });
    public ILocator NewProjectButton => _page.GetByRole(AriaRole.Button, new() { Name = "New project" });

    public DashboardPage(IPage page, TestSettings settings)
    {
        _page = page;
        _settings = settings;
    }

    public Task GotoAsync()
        => _page.GotoAsync($"{_settings.BaseUrl.TrimEnd('/')}/dashboard");

    public async Task SignOutAsync()
    {
        await UserMenu.ClickAsync();
        await _page.GetByRole(AriaRole.Menuitem, new() { Name = "Sign out" }).ClickAsync();
    }
}
