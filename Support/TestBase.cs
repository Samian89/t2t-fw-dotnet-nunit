using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace Talk2Test.E2E.Support;

/// <summary>
/// Base fixture for all UI tests. Provides shared settings and a logged-in
/// helper so individual tests focus on behavior, not plumbing.
/// </summary>
public abstract class TestBase : PageTest
{
    protected TestSettings Settings { get; private set; } = null!;

    [SetUp]
    public void TestBaseSetUp()
    {
        Settings = TestSettings.Load();
        Page.SetDefaultTimeout(Settings.DefaultTimeoutMs);
    }

    /// <summary>Navigate to a path relative to the configured base URL.</summary>
    protected Task GotoAsync(string path = "/")
        => Page.GotoAsync($"{Settings.BaseUrl.TrimEnd('/')}/{path.TrimStart('/')}");

    /// <summary>Perform a UI login using credentials from the environment.</summary>
    protected async Task LoginAsync()
    {
        var login = new Pages.LoginPage(Page, Settings);
        await login.GotoAsync();
        await login.LoginAsync(Settings.UserEmail, Settings.UserPassword);
    }
}
