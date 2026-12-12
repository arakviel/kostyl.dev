using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using ViberNotifier.Models;

namespace ViberNotifier.Viber;

// Business Messages через AlphaSMS: тип viber або viber+sms
public class AlphaViberSender(HttpClient http, IOptions<ViberOptions> options) : IViberSender
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<string> SendAsync(ViberMessage message, CancellationToken cancellationToken)
    {
        var alpha = options.Value.AlphaSms;
        var fallback = message.SmsText is not null;
        var operation = new
        {
            type = fallback ? "viber+sms" : "viber",
            id = message.Id,
            phone = long.Parse(message.Recipient.TrimStart('+')),
            viber_type = message.ButtonUrl is null ? "text" : "text+link",
            viber_signature = alpha.ViberSender,
            viber_message = message.Text,
            viber_button = message.ButtonText,
            viber_link = message.ButtonUrl,
            viber_lifetime = 3600,
            sms_signature = fallback ? alpha.SmsSender : null,
            sms_message = message.SmsText,
            hook = string.IsNullOrEmpty(options.Value.PublicUrl)
                ? null
                : $"{options.Value.PublicUrl}/webhooks/alphasms"
        };

        var request = new { auth = alpha.ApiKey, data = new[] { operation } };
        using var response = await http.PostAsJsonAsync("api/json.php", request, Json, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<AlphaResponse>(Json, cancellationToken);
        if (body is not { Success: true, Data.Length: > 0 })
            throw new ViberSendException($"AlphaSMS: {body?.Error ?? "порожня відповідь"}", isPermanent: false);

        var item = body.Data[0];
        return item is { Success: true, Data.MsgId: { } id }
            ? id.ToString()
            : throw new ViberSendException($"AlphaSMS: {item.Error}", isPermanent: true);
    }

    private record AlphaResponse(bool Success, string? Error, AlphaItem[]? Data);
    private record AlphaItem(bool Success, string? Error, AlphaData? Data);
    private record AlphaData(JsonElement? MsgId);
}
