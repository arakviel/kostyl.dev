using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;

// Звіти про доставку з такими самими заголовками та підписом, як у справжнього Gateway
public class Callbacks(IHttpClientFactory factory, IConfiguration configuration, IOptions<JsonOptions> json)
{
    public async Task SendAsync(string url, object report)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(report, json.Value.SerializerOptions);
        var key = SHA256.HashData(Encoding.UTF8.GetBytes(configuration["Token"]!));
        var client = factory.CreateClient();

        for (var attempt = 1; attempt <= 3; attempt++)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            byte[] data = [.. Encoding.UTF8.GetBytes(timestamp + "\n"), .. body];

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = new ByteArrayContent(body);
            request.Content.Headers.ContentType = new("application/json");
            request.Headers.Add("X-Request-Timestamp", timestamp);
            request.Headers.Add("X-Request-Signature",
                Convert.ToHexStringLower(HMACSHA256.HashData(key, data)));

            try
            {
                using var response = await client.SendAsync(request);
                if (response.IsSuccessStatusCode)
                    return;
            }
            catch (HttpRequestException)
            {
                // отримувач ще не запущений — спробуємо пізніше
            }

            await Task.Delay(1000 * attempt);
        }
    }
}
