using System.Text.Json;

namespace InnValidator.Services;

public interface IInnApiClient
{
    Task<string> GetInnAsync(CancellationToken cancellationToken = default);
}

public sealed class InnApiClient : IInnApiClient
{
    public const string Endpoint = "http://localhost:4444/TransferSimulator/inn";

    private readonly HttpClient _httpClient;

    public InnApiClient(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    }

    public async Task<string> GetInnAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(Endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var document = JsonDocument.Parse(json);

        if (!document.RootElement.TryGetProperty("value", out var value))
            throw new InvalidOperationException("В ответе API отсутствует поле value.");

        return value.GetString() ?? throw new InvalidOperationException("API вернул пустое значение ИНН.");
    }
}
