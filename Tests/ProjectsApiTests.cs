using System.Net;
using NUnit.Framework;
using Talk2Test.E2E.Support;

namespace Talk2Test.E2E.Tests;

[TestFixture]
[Category("API")]
public class ProjectsApiTests
{
    private TestSettings _settings = null!;
    private ApiClient _api = null!;

    [SetUp]
    public void SetUp()
    {
        _settings = TestSettings.Load();
        _api = new ApiClient(_settings);
    }

    [TearDown]
    public void TearDown() => _api.Dispose();

    [Test]
    [Description("The health endpoint reports the service is up.")]
    public async Task Health_ReturnsOk()
    {
        var resp = await _api.GetAsync("/api/health");

        Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var json = await ApiClient.ReadJsonAsync(resp);
        Assert.That(json.GetProperty("status").GetString(), Is.EqualTo("ok"));
    }

    [Test]
    [Description("Listing projects without auth is rejected.")]
    public async Task ListProjects_Unauthenticated_Returns401()
    {
        var resp = await _api.GetAsync("/api/projects");

        Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    [Description("Creating a project with a blank name is rejected with 400.")]
    public async Task CreateProject_BlankName_Returns400()
    {
        var resp = await _api.PostJsonAsync("/api/projects", new { name = "" });

        Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        var json = await ApiClient.ReadJsonAsync(resp);
        Assert.That(json.GetProperty("error").GetString(), Does.Contain("name"));
    }
}
