using System.Net.Http.Json;

namespace WebApp.Infrastructure;

/// <summary>Raw upstream response: status, body text and original Content-Type.</summary>
public sealed record FastApiResult(int Status, bool Ok, string Body, string? ContentType);

/// <summary>
/// Thin typed HttpClient for FastAPI. Knows nothing about specific endpoints;
/// base address, X-Internal-Key and Accept are configured in AddFastApi().
/// </summary>
public sealed class FastApiClient(HttpClient http)
{
    public Task<FastApiResult> GetAsync(
        string path,
        object? body = null,
        IDictionary<string, string>? headers = null,
        CancellationToken ct = default) =>
        SendAsync(HttpMethod.Get, path, body, headers, ct);

    public Task<FastApiResult> PostAsync(
        string path,
        object? body = null,
        IDictionary<string, string>? headers = null,
        CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, path, body, headers, ct);

    private async Task<FastApiResult> SendAsync(
        HttpMethod method,
        string path,
        object? body,
        IDictionary<string, string>? headers,
        CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path);

        if (body is not null)
            request.Content = JsonContent.Create(body);

        if (headers is not null)
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value);

        using var response = await http.SendAsync(request, ct);
        return await ParseResponseAsync(response, ct);
    }

    private static async Task<FastApiResult> ParseResponseAsync(
        HttpResponseMessage response, CancellationToken ct)
    {
        // Pass the body and Content-Type through untouched (JSON, HTML, text...).
        var body = await response.Content.ReadAsStringAsync(ct);
        var contentType = response.Content.Headers.ContentType?.ToString();

        return new FastApiResult((int)response.StatusCode, response.IsSuccessStatusCode, body, contentType);
    }
}