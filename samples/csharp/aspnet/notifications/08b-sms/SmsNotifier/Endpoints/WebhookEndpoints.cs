using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmsNotifier.Models;
using SmsNotifier.Sms;
using Twilio.Security;

namespace SmsNotifier.Endpoints;

// Звіти про доставку. Кожен провайдер підписує свій запит по-різному
public static class WebhookEndpoints
{
    public static void MapWebhookEndpoints(this WebApplication app)
    {
        app.MapPost("/webhooks/turbosms", TurboSms);
        app.MapPost("/webhooks/alphasms", AlphaSms);
        app.MapPost("/webhooks/twilio", Twilio);
    }

    // signature = SHA1(секретний ключ + id події)
    private static async Task<IResult> TurboSms(
        TurboReport report, AppDbContext db, IOptions<SmsOptions> options, ILoggerFactory loggers)
    {
        var expected = SHA1.HashData(Encoding.UTF8.GetBytes(
            options.Value.TurboSms.WebhookSecret + report.Id));

        if (!SameHex(expected, report.Signature))
            return Results.Unauthorized();

        SmsStatus? status = report.Data.Status switch
        {
            "DELIVRD" or "READ" => SmsStatus.Delivered,
            "EXPIRED" or "UNDELIV" or "REJECTD" => SmsStatus.Failed,
            _ => null
        };

        return await ApplyAsync(db, loggers, "turbosms", report.Data.MessageId, status, report.Data.Status);
    }

    // X-Signature = SHA256(тіло запиту + API-ключ)
    private static async Task<IResult> AlphaSms(
        HttpRequest request, AppDbContext db, IOptions<SmsOptions> options, ILoggerFactory loggers)
    {
        // Підпис рахують за тими самими байтами, що прийшли: спершу читаємо тіло як рядок
        using var reader = new StreamReader(request.Body);
        var body = await reader.ReadToEndAsync();

        var expected = SHA256.HashData(Encoding.UTF8.GetBytes(body + options.Value.AlphaSms.ApiKey));
        if (!SameHex(expected, request.Headers["X-Signature"]))
            return Results.Unauthorized();

        var report = JsonSerializer.Deserialize<AlphaReport>(body, JsonSerializerOptions.Web);
        if (report is null)
            return Results.BadRequest();

        SmsStatus? status = report.Status switch
        {
            "DELIVERED" or "READ" => SmsStatus.Delivered,
            "EXPIRED" or "UNDELIVERABLE" or "REJECTED" or "FILTERED" or "NO ROUTE"
                or "INVALID DESTINATION ADDRESS" or "INVALID SOURCE ADDRESS" => SmsStatus.Failed,
            _ => null   // проміжні статуси нас не цікавлять
        };

        return await ApplyAsync(db, loggers, "alphasms", report.MsgId, status, report.Status);
    }

    // X-Twilio-Signature перевіряє RequestValidator із SDK
    private static async Task<IResult> Twilio(
        HttpRequest request, AppDbContext db, IOptions<SmsOptions> options, ILoggerFactory loggers)
    {
        var form = await request.ReadFormAsync();
        var parameters = form.ToDictionary(p => p.Key, p => p.Value.ToString());

        // Підписана саме та адреса, яку ми передали в StatusCallback
        var url = $"{options.Value.PublicUrl}/webhooks/twilio";
        var validator = new RequestValidator(options.Value.Twilio.AuthToken);

        var signature = request.Headers["X-Twilio-Signature"].ToString();
        if (signature is "" || !validator.Validate(url, parameters, signature))
            return Results.Unauthorized();

        var messageStatus = parameters.GetValueOrDefault("MessageStatus", "");
        SmsStatus? status = messageStatus switch
        {
            "delivered" => SmsStatus.Delivered,
            "undelivered" or "failed" => SmsStatus.Failed,
            _ => null
        };

        return await ApplyAsync(db, loggers, "twilio",
            parameters.GetValueOrDefault("MessageSid", ""), status, messageStatus);
    }

    private static async Task<IResult> ApplyAsync(
        AppDbContext db, ILoggerFactory loggers, string provider,
        string? messageId, SmsStatus? status, string? providerStatus)
    {
        if (status is null || messageId is null)
            return Results.Ok();

        var sms = await db.Messages.FirstOrDefaultAsync(
            s => s.Provider == provider && s.ProviderMessageId == messageId);

        // Звіт міг випередити збереження ProviderMessageId: 503 просить повторити
        if (sms is null)
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);

        // Повторний звіт нічого не змінює
        if (sms.Status == SmsStatus.Sent)
        {
            sms.Status = status.Value;
            if (status == SmsStatus.Delivered)
                sms.DeliveredAt = DateTime.UtcNow;
            else
                sms.LastError = $"Звіт про доставку: {providerStatus}";

            await db.SaveChangesAsync();
            loggers.CreateLogger("SmsReports")
                .LogInformation("SMS {Id}: {Status} ({ProviderStatus})", sms.Id, sms.Status, providerStatus);
        }

        return Results.Ok();
    }

    // Порівняння за сталий час: тривалість не підказує, скільки символів збіглося
    private static bool SameHex(byte[] expected, string? actualHex)
    {
        Span<byte> actual = stackalloc byte[32];
        return actualHex is not null
               && Convert.FromHexString(actualHex, actual, out _, out var written) == System.Buffers.OperationStatus.Done
               && CryptographicOperations.FixedTimeEquals(expected, actual[..written]);
    }

    private record TurboReport(string Id, string Signature, string Type, TurboReportData Data);

    private record TurboReportData(
        [property: JsonPropertyName("message_id")] string MessageId, string Status);

    private record AlphaReport(
        string? Id, [property: JsonPropertyName("msg_id")] string? MsgId, string? Status);
}
