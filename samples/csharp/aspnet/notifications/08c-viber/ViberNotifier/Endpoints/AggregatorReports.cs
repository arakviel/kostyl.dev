using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ViberNotifier.Models;
using ViberNotifier.Viber;

namespace ViberNotifier.Endpoints;

// Звіти про доставку від агрегаторів. Показують, яким каналом дійшло повідомлення
public static class AggregatorReports
{
    public static void MapAggregatorReports(this WebApplication app)
    {
        app.MapPost("/webhooks/turbosms", async (TurboReport report, AppDbContext db, IOptions<ViberOptions> options) =>
        {
            var expected = SHA1.HashData(Encoding.UTF8.GetBytes(options.Value.TurboSms.WebhookSecret + report.Id));
            if (!SameHex(expected, report.Signature))
                return Results.Unauthorized();

            var channel = report.Data.Channel ?? (report.Type.Contains("SMS") ? "sms" : "viber");
            MessageStatus? status = report.Data.Status switch
            {
                "DELIVRD" => MessageStatus.Delivered,
                "READ" => MessageStatus.Seen,
                "EXPIRED" or "UNDELIV" or "REJECTD" => MessageStatus.Failed,
                _ => null
            };
            return await ApplyAsync(db, "turbosms", report.Data.MessageId, status, channel, report.Data.Status);
        });

        app.MapPost("/webhooks/alphasms", async (HttpRequest request, AppDbContext db, IOptions<ViberOptions> options) =>
        {
            using var reader = new StreamReader(request.Body);
            var body = await reader.ReadToEndAsync();

            var expected = SHA256.HashData(Encoding.UTF8.GetBytes(body + options.Value.AlphaSms.ApiKey));
            if (!SameHex(expected, request.Headers["X-Signature"]))
                return Results.Unauthorized();

            var report = JsonSerializer.Deserialize<AlphaReport>(body, JsonSerializerOptions.Web)!;
            MessageStatus? status = report.Status switch
            {
                "DELIVERED" => MessageStatus.Delivered,
                "READ" => MessageStatus.Seen,
                "EXPIRED" or "UNDELIVERABLE" or "REJECTED" => MessageStatus.Failed,
                _ => null
            };
            return await ApplyAsync(db, "alphasms", report.MsgId, status, report.Type, report.Status);
        });
    }

    private static async Task<IResult> ApplyAsync(
        AppDbContext db, string channel, string? messageId,
        MessageStatus? status, string? deliveredVia, string? providerStatus)
    {
        if (status is null || messageId is null)
            return Results.Ok();

        var message = await db.Messages
            .FirstOrDefaultAsync(m => m.Channel == channel && m.ProviderMessageId == messageId);
        if (message is null)
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);

        // Гібридна відправка: Viber не доставлено, але ще буде SMS. Чекаємо на її звіт
        if (status == MessageStatus.Failed && deliveredVia == "viber" && message.SmsText is not null)
            return Results.Ok();

        if (message.Status < status && message.Status != MessageStatus.Failed)
        {
            message.Status = status.Value;
            message.DeliveredVia = deliveredVia;
            if (status == MessageStatus.Failed)
                message.LastError = $"Звіт про доставку: {providerStatus}";
            await db.SaveChangesAsync();
        }

        return Results.Ok();
    }

    private static bool SameHex(byte[] expected, string? actualHex)
    {
        Span<byte> actual = stackalloc byte[32];
        return actualHex is not null
               && Convert.FromHexString(actualHex, actual, out _, out var written) == System.Buffers.OperationStatus.Done
               && CryptographicOperations.FixedTimeEquals(expected, actual[..written]);
    }

    private record TurboReport(string Id, string Signature, string Type, TurboReportData Data);
    private record TurboReportData(
        [property: JsonPropertyName("message_id")] string MessageId, string Status, string? Channel);
    private record AlphaReport([property: JsonPropertyName("msg_id")] string? MsgId, string? Status, string? Type);
}
