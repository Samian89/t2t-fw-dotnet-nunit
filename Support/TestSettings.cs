using Microsoft.Extensions.Configuration;

namespace Talk2Test.E2E.Support;

/// <summary>
/// Strongly-typed access to test configuration, loaded from appsettings.json
/// and overridable by environment variables (CI-friendly).
/// </summary>
public sealed class TestSettings
{
    public string BaseUrl { get; }
    public string ApiBaseUrl { get; }
    public bool Headless { get; }
    public int DefaultTimeoutMs { get; }

    public string UserEmail =>
        Environment.GetEnvironmentVariable("TEST_USER_EMAIL")
        ?? throw new InvalidOperationException("TEST_USER_EMAIL is not set");

    public string UserPassword =>
        Environment.GetEnvironmentVariable("TEST_USER_PASSWORD")
        ?? throw new InvalidOperationException("TEST_USER_PASSWORD is not set");

    private TestSettings(IConfiguration cfg)
    {
        var section = cfg.GetSection("TestSettings");
        BaseUrl = section["BaseUrl"] ?? "https://demo.talk2test.ai";
        ApiBaseUrl = section["ApiBaseUrl"] ?? "https://api.demo.talk2test.ai";
        Headless = bool.TryParse(section["Headless"], out var h) ? h : true;
        DefaultTimeoutMs = int.TryParse(section["DefaultTimeoutMs"], out var t) ? t : 30000;
    }

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables(prefix: "T2T_")
            .Build();
        return new TestSettings(config);
    }
}
