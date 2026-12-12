using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using ViberNotifier.Models;

namespace ViberNotifier.Viber;

// Viber Bot API: два методи, потрібні для сповіщень
public class BotApi(HttpClient http, IOptions<ViberOptions> options) : IViberSender
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    // Отримувач недоступний назавжди: не Viber, не підписаний, бот заблоковано, стара версія
    private static readonly int[] Permanent = [5, 6, 7, 9, 11, 13, 21];

    public async Task<BotResponse> SetWebhookAsync(string url, CancellationToken cancellationToken)
    {
        var request = new
        {
            url,
            event_types = new[] { "delivered", "seen", "failed", "subscribed", "unsubscribed", "conversation_started", "message" },
            send_name = true,
            send_photo = false
        };
        return await CallAsync("pa/set_webhook", request, cancellationToken);
    }

    public async Task<string> SendAsync(ViberMessage message, CancellationToken cancellationToken)
    {
        var request = new
        {
            receiver = message.Recipient,
            sender = new { name = options.Value.Bot.Name },
            type = "text",
            text = message.Text,
            keyboard = message.ButtonUrl is null ? null : Keyboard(message.ButtonText!, message.ButtonUrl)
        };

        var result = await CallAsync("pa/send_message", request, cancellationToken);

        return result.Status == 0 && result.MessageToken is { } token
            ? token.ToString()
            : throw new ViberSendException(
                $"Viber {result.Status}: {result.StatusMessage}", Permanent.Contains(result.Status));
    }

    // Назви полів клавіатури у Viber пишуться з великої літери
    private static Dictionary<string, object> Keyboard(string text, string url) => new()
    {
        ["Type"] = "keyboard",
        ["DefaultHeight"] = false,
        ["Buttons"] = new[]
        {
            new Dictionary<string, object> { ["ActionType"] = "open-url", ["ActionBody"] = url, ["Text"] = text }
        }
    };

    private async Task<BotResponse> CallAsync(string method, object request, CancellationToken cancellationToken)
    {
        using var response = await http.PostAsJsonAsync(method, request, Json, cancellationToken);
        response.EnsureSuccessStatusCode();   // помилки API теж приходять з HTTP 200, у полі status
        return await response.Content.ReadFromJsonAsync<BotResponse>(Json, cancellationToken)
               ?? throw new ViberSendException("Viber: порожня відповідь", isPermanent: false);
    }

    // X-Viber-Content-Signature = HMAC-SHA256 тіла запиту з Auth Token як ключем
    public static bool IsValidSignature(string body, string? signature, string token)
    {
        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(token), Encoding.UTF8.GetBytes(body));
        Span<byte> actual = stackalloc byte[32];
        return signature is not null
               && Convert.FromHexString(signature, actual, out _, out var written) == System.Buffers.OperationStatus.Done
               && CryptographicOperations.FixedTimeEquals(expected, actual[..written]);
    }
}

public record BotResponse(int Status, string StatusMessage, long? MessageToken);
