using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodeVerifier.Gateway;

public class GatewayException(string error) : Exception($"Telegram Gateway: {error}")
{
    public string Error { get; } = error;
}

public class GatewayClient(HttpClient http)
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public Task<RequestStatus> CheckSendAbilityAsync(string phone, CancellationToken ct) =>
        CallAsync<RequestStatus>("checkSendAbility", new { PhoneNumber = phone }, ct);

    public Task<RequestStatus> SendVerificationMessageAsync(SendRequest request, CancellationToken ct) =>
        CallAsync<RequestStatus>("sendVerificationMessage", request, ct);

    public Task<RequestStatus> CheckVerificationStatusAsync(
        string requestId, string code, CancellationToken ct) =>
        CallAsync<RequestStatus>("checkVerificationStatus", new { RequestId = requestId, Code = code }, ct);

    public Task<bool> RevokeAsync(string requestId, CancellationToken ct) =>
        CallAsync<bool>("revokeVerificationMessage", new { RequestId = requestId }, ct);

    private async Task<T> CallAsync<T>(string method, object body, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync(method, body, Json, ct);
        response.EnsureSuccessStatusCode();

        // Помилки приходять із HTTP 200, тому вирішує поле ok, а не код статусу
        var envelope = await response.Content.ReadFromJsonAsync<GatewayResponse<T>>(Json, ct)
            ?? throw new GatewayException("EMPTY_RESPONSE");

        return envelope.Ok
            ? envelope.Result!
            : throw new GatewayException(envelope.Error ?? "UNKNOWN_ERROR");
    }
}
