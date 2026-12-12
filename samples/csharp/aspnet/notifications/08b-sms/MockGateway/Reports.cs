using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

// Через дві секунди після приймання надсилає звіт про доставку, як справжній сервіс
public class Reports(IHttpClientFactory factory, ILogger<Reports> logger)
{
    // TurboSMS і AlphaSMS повторюють webhook, доки не отримають успіх; Twilio — ні
    public void Schedule(MockMessage message, Func<bool, HttpRequestMessage> build, int attempts = 3)
    {
        var delivered = !message.Phone.EndsWith("03");

        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2));
            message.Status = delivered ? "доставлено" : "не доставлено";

            for (var attempt = 1; attempt <= attempts; attempt++)
            {
                try
                {
                    using var request = build(delivered);
                    using var response = await factory.CreateClient().SendAsync(request);
                    logger.LogInformation("Звіт {Provider} -> {Url}: {Code}",
                        message.Provider, request.RequestUri, (int)response.StatusCode);
                    if (response.IsSuccessStatusCode)
                        return;
                }
                catch (HttpRequestException ex)
                {
                    logger.LogWarning("Звіт не доставлено: {Error}", ex.Message);
                }

                await Task.Delay(TimeSpan.FromSeconds(5));
            }
        });
    }

    public static HttpRequestMessage TurboSms(string appUrl, MockMessage message, bool delivered)
    {
        var eventId = Guid.NewGuid().ToString();
        var signature = Convert.ToHexStringLower(SHA1.HashData(Encoding.UTF8.GetBytes("mock-secret" + eventId)));

        return new HttpRequestMessage(HttpMethod.Post, $"{appUrl}/webhooks/turbosms")
        {
            Content = JsonContent.Create(new
            {
                id = eventId,
                signature,
                type = "DLR_SMS_API",
                data = new { message_id = message.Id, status = delivered ? "DELIVRD" : "UNDELIV" }
            })
        };
    }

    public static HttpRequestMessage AlphaSms(string hook, long id, MockMessage message, bool delivered)
    {
        var body = JsonSerializer.Serialize(new
        {
            id = id.ToString(),
            msg_id = message.Id,
            type = "sms",
            status = delivered ? "DELIVERED" : "UNDELIVERABLE",
            success = delivered
        });

        var request = new HttpRequestMessage(HttpMethod.Post, hook)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("X-Signature",
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(body + "mock-key"))));
        return request;
    }

    public static HttpRequestMessage Twilio(string callback, MockMessage message, bool delivered)
    {
        var form = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["MessageSid"] = message.Id,
            ["MessageStatus"] = delivered ? "delivered" : "undelivered",
            ["To"] = "+" + message.Phone
        };

        // Алгоритм Twilio: URL + усі поля за абеткою, HMAC-SHA1 з Auth Token
        var data = callback + string.Concat(form.Select(p => p.Key + p.Value));
        var signature = Convert.ToBase64String(
            HMACSHA1.HashData(Encoding.UTF8.GetBytes("mock-token"), Encoding.UTF8.GetBytes(data)));

        var request = new HttpRequestMessage(HttpMethod.Post, callback) { Content = new FormUrlEncodedContent(form) };
        request.Headers.Add("X-Twilio-Signature", signature);
        return request;
    }
}
