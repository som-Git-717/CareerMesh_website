using System.Net.Http.Json;

namespace Tescra.Api.Services;

public class ResumeMlClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    public ResumeMlClient(HttpClient http, IConfiguration config)
    {
        _http = http; _config = config;
    }

    public async Task<object?> ExtractEntitiesAsync(string text, CancellationToken ct = default)
    {
        var baseUrl = _config.GetValue<string>("MlService:BaseUrl");
        if (string.IsNullOrWhiteSpace(baseUrl)) return null; // ML optional
        try
        {
            var resp = await _http.PostAsJsonAsync($"{baseUrl.TrimEnd('/')}/ml/ner", new { text }, ct);
            if (!resp.IsSuccessStatusCode) return null;
            return await resp.Content.ReadFromJsonAsync<object>(cancellationToken: ct);
        }
        catch
        {
            return null;
        }
    }
}

