using Microsoft.Playwright;
using Talk2Test.E2E.Support;

namespace Talk2Test.E2E.Pages;

/// <summary>Page object for the login screen.</summary>
public sealed class LoginPage
{
    private readonly IPage _page;
    private readonly TestSettings _settings;

    private ILocator EmailInput => _page.GetByLabel("Email");
    private ILocator PasswordInput => _page.GetByLabel("Password");
    private ILocator SubmitButton => _page.GetByRole(AriaRole.Button, new() { Name = "Sign in" });
    private ILocator ErrorBanner => _page.GetByRole(AriaRole.Alert);

    public LoginPage(IPage page, TestSettings settings)
    {
        _page = page;
        _settings = settings;
    }

    public Task GotoAsync()
        => _page.GotoAsync($"{_settings.BaseUrl.TrimEnd('/')}/login");

    public async Task LoginAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await SubmitButton.ClickAsync();
    }

    public Task<string> GetErrorTextAsync() => ErrorBanner.InnerTextAsync();
    public ILocator Error => ErrorBanner;
}
