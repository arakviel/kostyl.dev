using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace M2mWorker;

public sealed record KeycloakClientOptions(
    string TokenEndpoint,
    string ClientId,
    string ClientSecret,
    string? Scope = null);

/// <summary>
/// Потокобезпечний клієнт для отримання й кешування M2M access_token за Client Credentials Flow.
/// </summary>
public sealed class KeycloakTokenService : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly KeycloakClientOptions _options;
    private readonly ILogger<KeycloakTokenService> _logger;
    private readonly TimeProvider _timeProvider;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private string? _cachedToken;
    private DateTimeOffset _expiresAt = DateTimeOffset.MinValue;

    private static readonly TimeSpan RefreshBuffer = TimeSpan.FromSeconds(30);

    public KeycloakTokenService(
        HttpClient httpClient,
        KeycloakClientOptions options,
        ILogger<KeycloakTokenService> logger,
        TimeProvider? timeProvider = null)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken ct = default)
    {
        if (HasValidCachedToken())
        {
            return _cachedToken!;
        }

        await _lock.WaitAsync(ct);
        try
        {
            // Повторна перевірка після отримання блокування захищає від thundering herd
            if (HasValidCachedToken())
            {
                return _cachedToken!;
            }

            _logger.LogInformation("Запит нового M2M токена для клієнта {ClientId}...", _options.ClientId);

            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = _options.ClientId,
                ["client_secret"] = _options.ClientSecret
            };

            if (!string.IsNullOrWhiteSpace(_options.Scope))
            {
                form["scope"] = _options.Scope;
            }

            using var response = await _httpClient.PostAsync(
                _options.TokenEndpoint,
                new FormUrlEncodedContent(form),
                ct);

            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: ct)
                ?? throw new InvalidOperationException("Порожня відповідь від token endpoint.");

            _cachedToken = payload.AccessToken;
            _expiresAt = _timeProvider.GetUtcNow().AddSeconds(payload.ExpiresIn);

            _logger.LogInformation("Отримано M2M токен, термін дії: {ExpiresIn} с.", payload.ExpiresIn);
            return _cachedToken;
        }
        finally
        {
            _lock.Release();
        }
    }

    private bool HasValidCachedToken() =>
        _cachedToken is not null &&
        _timeProvider.GetUtcNow() < _expiresAt - RefreshBuffer;

    public void Dispose() => _lock.Dispose();

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);
}
