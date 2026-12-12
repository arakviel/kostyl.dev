using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

// Надсилає застосунку підписані запити так, як це роблять Viber, TurboSMS і AlphaSMS
public class Callbacks(IHttpClientFactory factory, ILogger<Callbacks> logger)
{
    // X-Viber-Content-Signature = HMAC-SHA256(тіло, Auth Token)
    public Task<bool> ViberAsync(string url, object payload)
    {
        var body = JsonSerializer.Serialize(payload);
        var signature = Convert.ToHexStringLower(HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(Secrets.ViberToken), Encoding.UTF8.GetBytes(body)));
        return PostAsync(url, body, ("X-Viber-Content-Signature", signature));
    }

    public Task<bool> TurboSmsAsync(string url, string messageId, string status, string channel)
    {
        var eventId = Guid.NewGuid().ToString();
        var signature = Convert.ToHexStringLower(
            SHA1.HashData(Encoding.UTF8.GetBytes(Secrets.TurboWebhook + eventId)));
        var body = JsonSerializer.Serialize(new
        {
            id = eventId,
            signature,
            type = channel == "sms" ? "DLR_SMS_API" : "DLR_VIBER_API",
            data = new { message_id = messageId, status, channel }
        });
        return PostAsync(url, body, null);
    }

    public Task<bool> AlphaSmsAsync(string url, long id, string messageId, string status, string type)
    {
        var body = JsonSerializer.Serialize(new
        {
            id = id.ToString(), msg_id = messageId, type, status, success = status is "DELIVERED" or "READ"
        });
        var signature = Convert.ToHexStringLower(
            SHA256.HashData(Encoding.UTF8.GetBytes(body + Secrets.AlphaKey)));
        return PostAsync(url, body, ("X-Signature", signature));
    }

    private async Task<bool> PostAsync(string url, string body, (string Name, string Value)? header)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        if (header is { } h)
            request.Headers.Add(h.Name, h.Value);

        try
        {
            using var response = await factory.CreateClient().SendAsync(request);
            logger.LogInformation("Подія -> {Url}: {Code}", url, (int)response.StatusCode);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning("Застосунок недоступний: {Error}", ex.Message);
            return false;
        }
    }
}

public static class Secrets
{
    public const string ViberToken = "mock-viber-token";
    public const string TurboWebhook = "mock-secret";
    public const string AlphaKey = "mock-key";
}
