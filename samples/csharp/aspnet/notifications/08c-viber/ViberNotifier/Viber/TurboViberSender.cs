using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using ViberNotifier.Models;

namespace ViberNotifier.Viber;

// Business Messages через TurboSMS. Об'єкт sms вмикає гібридну відправку
public class TurboViberSender(HttpClient http, IOptions<ViberOptions> options) : IViberSender
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    // Коди 2xx–4xx: помилка в самому запиті. Винятки (баланс, дублікат, ліміти) минають із часом
    private static bool IsPermanent(int code) =>
        code is >= 200 and < 500 and not (203 or 427 or 428 or 436 or 437 or 438);

    public async Task<string> SendAsync(ViberMessage message, CancellationToken cancellationToken)
    {
        var turbo = options.Value.TurboSms;
        var request = new
        {
            recipients = new[] { message.Recipient.TrimStart('+') },
            viber = new
            {
                sender = turbo.ViberSender,
                text = message.Text,
                caption = message.ButtonText,   // напис на кнопці
                action = message.ButtonUrl,     // куди веде кнопка
                ttl = 3600                      // секунд на доставку у Viber
            },
            sms = message.SmsText is null ? null : new { sender = turbo.SmsSender, text = message.SmsText },
            sequence_id = message.RequestId
        };

        using var response = await http.PostAsJsonAsync("message/send.json", request, Json, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<TurboResponse>(Json, cancellationToken);
        var recipient = body?.ResponseResult?.FirstOrDefault();

        if (recipient?.MessageId is { } messageId)
            return messageId;

        var code = recipient?.ResponseCode ?? body?.ResponseCode ?? -1;
        var status = recipient?.ResponseStatus ?? body?.ResponseStatus ?? "EMPTY_RESPONSE";
        throw new ViberSendException($"TurboSMS {code}: {status}", IsPermanent(code));
    }

    private record TurboResponse(int ResponseCode, string ResponseStatus, TurboRecipient[]? ResponseResult);

    private record TurboRecipient(int ResponseCode, string ResponseStatus, string? MessageId);
}
