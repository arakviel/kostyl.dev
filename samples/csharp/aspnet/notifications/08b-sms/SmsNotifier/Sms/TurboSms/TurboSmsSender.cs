using System.Text.Json;
using Microsoft.Extensions.Options;
using SmsNotifier.Models;

namespace SmsNotifier.Sms.TurboSms;

public class TurboSmsSender(HttpClient http, IOptions<SmsOptions> options) : ISmsSender
{
    // Поля API названі у snake_case: response_code, message_id
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    // Коди 2xx–4xx: помилка в самому запиті, повтор її не виправить. Винятки минають із часом:
    // 203 — поповнити баланс, 427 — дублікат за 90 с, 428 і 436–438 — ліміти частоти та витрат
    private static bool IsPermanent(int code) =>
        code is >= 200 and < 500 and not (203 or 427 or 428 or 436 or 437 or 438);

    public async Task<string> SendAsync(OutgoingSms sms, CancellationToken cancellationToken)
    {
        var request = new
        {
            recipients = new[] { sms.Phone.TrimStart('+') },
            sms = new { sender = options.Value.TurboSms.Sender, text = sms.Text },
            sequence_id = sms.RequestId
        };

        using var response = await http.PostAsJsonAsync("message/send.json", request, cancellationToken);
        response.EnsureSuccessStatusCode();   // API відповідає 200 на кожен коректний запит

        var body = await response.Content.ReadFromJsonAsync<TurboResponse>(Json, cancellationToken);
        var recipient = body?.ResponseResult?.FirstOrDefault();

        // message_id є і після коду 507: запит із таким sequence_id вже виконано раніше
        if (recipient?.MessageId is { } messageId)
            return messageId;

        var code = recipient?.ResponseCode ?? body?.ResponseCode ?? -1;
        var status = recipient?.ResponseStatus ?? body?.ResponseStatus ?? "EMPTY_RESPONSE";
        throw new SmsSendException($"TurboSMS {code}: {status}", IsPermanent(code));
    }

    private record TurboResponse(int ResponseCode, string ResponseStatus, TurboRecipient[]? ResponseResult);

    private record TurboRecipient(string? Phone, int ResponseCode, string ResponseStatus, string? MessageId);
}
