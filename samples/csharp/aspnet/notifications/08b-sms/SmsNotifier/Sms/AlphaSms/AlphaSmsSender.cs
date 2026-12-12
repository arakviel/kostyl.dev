using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using SmsNotifier.Models;

namespace SmsNotifier.Sms.AlphaSms;

public class AlphaSmsSender(HttpClient http, IOptions<SmsOptions> options) : ISmsSender
{
    // Необов'язкові поля без значення (hook) не надсилаються зовсім
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<string> SendAsync(OutgoingSms sms, CancellationToken cancellationToken)
    {
        // Попередня спроба могла дійти до шлюзу: спершу питаємо статус за власним id
        if (sms.Attempts > 1)
        {
            var known = await CallAsync(new { type = "status", id = sms.Id }, cancellationToken);
            if (known.Success && known.Data?.MsgId is { } existing)
                return existing.ToString();
        }

        var result = await CallAsync(new
        {
            type = "sms",
            id = sms.Id,
            phone = long.Parse(sms.Phone.TrimStart('+')),
            sms_signature = options.Value.AlphaSms.Sender,
            sms_message = sms.Text,
            hook = options.Value.CallbackUrl("/webhooks/alphasms")
        }, cancellationToken);

        if (result.Success && result.Data?.MsgId is { } messageId)
            return messageId.ToString();

        // Помилка в окремій операції стосується даних повідомлення
        throw new SmsSendException($"AlphaSMS: {result.Error}", isPermanent: true);
    }

    // Один endpoint для всіх операцій, тип задає поле type
    private async Task<AlphaItem> CallAsync(object operation, CancellationToken cancellationToken)
    {
        var request = new { auth = options.Value.AlphaSms.ApiKey, data = new[] { operation } };

        using var response = await http.PostAsJsonAsync("api/json.php", request, Json, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<AlphaResponse>(cancellationToken);

        // Відхилено весь запит (наприклад, неправильний ключ): повідомлення тут ні до чого
        if (body is not { Success: true, Data.Length: > 0 })
            throw new SmsSendException($"AlphaSMS: {body?.Error ?? "порожня відповідь"}", isPermanent: false);

        return body.Data[0];
    }

    private record AlphaResponse(bool Success, string? Error, AlphaItem[]? Data);

    private record AlphaItem(bool Success, string? Error, AlphaData? Data);

    private record AlphaData(
        [property: JsonPropertyName("msg_id")] JsonElement? MsgId);
}
