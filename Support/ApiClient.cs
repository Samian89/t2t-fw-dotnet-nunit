using System.Net.Http.Json;
using System.Text.Json;

namespace Talk2Test.E2E.Support;

/// <summary>Thin HTTP helper for API-level tests.</summary>
public sealed class ApiClient : IDisposable
{
    private readonly HttpClient _http;

    public ApiClient(TestSettings settings)
    {
        _http = new HttpClient { BaseAddress = new Uri(settings.ApiBaseUrl) };
    }

    public Task<HttpResponseMessage> GetAsync(string path) => _http.GetAsync(path);

    public Task<HttpResponseMessage> PostJsonAsync(string path, object body)
        => _http.PostAsJsonAsync(path, body);

    public static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage resp)
    {
        var stream = await resp.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        return doc.RootElement.Clone();
    }

    public void Dispose() => _http.Dispose();
}
