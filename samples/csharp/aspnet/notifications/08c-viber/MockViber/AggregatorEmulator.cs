using System.Text.Json;

// Business Messages у TurboSMS та AlphaSMS. Дві останні цифри номера задають сценарій:
//   01 — неправильний номер (відмова назавжди)
//   02 — перша спроба отримує HTTP 503
//   03 — на номері немає Viber: іде резервна SMS, а без неї — не доставлено
public static class AggregatorEmulator
{
    public static void MapAggregators(this WebApplication app, string appUrl)
    {
        app.MapPost("/turbosms/message/send.json", (JsonElement body, HttpRequest request, World world, Callbacks callbacks) =>
        {
            if (request.Headers.Authorization != "Bearer mock-token")
                return Turbo(105, "REQUIRED_AUTH", null);

            var phone = body.GetProperty("recipients")[0].GetString()!;
            if (phone.EndsWith("01"))
                return Turbo(802, "SUCCESS_MESSAGE_PARTIAL_ACCEPTED", new[]
                {
                    new { phone, response_code = 305, message_id = (string?)null, response_status = "INVALID_PHONE" }
                });
            if (phone.EndsWith("02") && world.NextAttempt("turbo" + phone) == 1)
                return Results.StatusCode(503);

            var viber = body.GetProperty("viber");
            var sms = body.TryGetProperty("sms", out var s) ? s.GetProperty("text").GetString() : null;
            var entry = new BusinessEntry("turbosms", phone, viber.GetProperty("text").GetString()!,
                Optional(viber, "caption"), Guid.NewGuid().ToString());
            world.Business.Enqueue(entry);

            _ = DeliverAsync(entry, sms,
                (status, channel) => callbacks.TurboSmsAsync($"{appUrl}/webhooks/turbosms", entry.Id, status, channel),
                delivered: "DELIVRD", read: "READ", failed: "UNDELIV");

            return Turbo(0, "OK", new[]
            {
                new { phone, response_code = 0, message_id = (string?)entry.Id, response_status = "OK" }
            });

            static IResult Turbo(int code, string status, object? result) =>
                Results.Json(new { response_code = code, response_status = status, response_result = result });
        });

        app.MapPost("/alphasms/api/json.php", (JsonElement body, World world, Callbacks callbacks) =>
        {
            if (body.GetProperty("auth").GetString() != Secrets.AlphaKey)
                return Results.Json(new { success = false, error = "Access denied" });

            var operation = body.GetProperty("data")[0];
            var id = operation.GetProperty("id").GetInt64();
            var phone = operation.GetProperty("phone").GetInt64().ToString();

            if (phone.EndsWith("01"))
                return Alpha(new { success = false, error = "Invalid phone number" });
            if (phone.EndsWith("02") && world.NextAttempt("alpha" + phone) == 1)
                return Results.StatusCode(503);

            var messageId = Random.Shared.Next(100_000_000, 999_999_999).ToString();
            var entry = new BusinessEntry("alphasms", phone, operation.GetProperty("viber_message").GetString()!,
                Optional(operation, "viber_button"), messageId);
            world.Business.Enqueue(entry);

            var hook = operation.GetProperty("hook").GetString()!;
            _ = DeliverAsync(entry, Optional(operation, "sms_message"),
                (status, channel) => callbacks.AlphaSmsAsync(hook, id, messageId, status, channel),
                delivered: "DELIVERED", read: "READ", failed: "UNDELIVERABLE");

            return Alpha(new { success = true, data = new { id, msg_id = long.Parse(messageId), parts = 1 } });

            static IResult Alpha(object item) => Results.Json(new { success = true, data = new[] { item } });
        });
    }

    private static string? Optional(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) ? value.GetString() : null;

    private static async Task DeliverAsync(BusinessEntry entry, string? smsText,
        Func<string, string, Task<bool>> report, string delivered, string read, string failed)
    {
        await Task.Delay(TimeSpan.FromSeconds(1.5));
        entry.Shown = entry.Text;

        if (entry.Phone.EndsWith("03"))
        {
            entry.Status = "немає Viber";
            entry.Shown = "";
            await report(failed, "viber");
            if (smsText is null)
                return;

            await Task.Delay(TimeSpan.FromSeconds(1.5));
            (entry.Channel, entry.Shown, entry.Status) = ("sms", smsText, "доставлено");
            await report(delivered, "sms");
            return;
        }

        entry.Status = "доставлено";
        await report(delivered, "viber");
        await Task.Delay(TimeSpan.FromSeconds(1.5));
        entry.Status = "прочитано";
        await report(read, "viber");
    }
}
