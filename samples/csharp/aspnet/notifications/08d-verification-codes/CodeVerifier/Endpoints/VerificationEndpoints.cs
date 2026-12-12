using CodeVerifier.Gateway;
using CodeVerifier.Models;
using CodeVerifier.Verification;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CodeVerifier.Endpoints;

public record StartRequest(string Phone);
public record CheckRequest(string Code);

public static class VerificationEndpoints
{
    private const int MaxAttempts = 5;

    public static void MapVerification(this WebApplication app)
    {
        app.MapPost("/verification", StartAsync);
        app.MapPost("/verification/{id:guid}/check", CheckAsync);
        app.MapGet("/verification/{id:guid}", GetAsync);
        app.MapDelete("/verification/{id:guid}", RevokeAsync);
    }

    private static async Task<IResult> StartAsync(
        StartRequest request, AppDbContext db, GatewayClient gateway, SmsFallback sms,
        IOptions<GatewayOptions> settings, ILogger<GatewayClient> logger, CancellationToken ct)
    {
        if (!PhoneNumber.TryNormalize(request.Phone, out var phone))
            return Results.BadRequest(new { message = "Очікується номер у форматі +380XXXXXXXXX." });

        // Кожна відправка коштує грошей: не частіше разу на хвилину та п'яти разів на годину
        var now = DateTime.UtcNow;
        var recent = await db.Verifications
            .Where(v => v.Phone == phone && v.CreatedAt > now.AddHours(-1))
            .Select(v => v.CreatedAt)
            .ToListAsync(ct);
        if (recent.Count >= 5 || recent.Any(created => created > now.AddMinutes(-1)))
            return Results.Json(new { message = "Зачекайте перед повторним запитом." }, statusCode: 429);

        var options = settings.Value;
        var verification = new PhoneVerification
        {
            Phone = phone, CreatedAt = now, ExpiresAt = now.AddSeconds(options.TtlSeconds)
        };

        try
        {
            // 1. Чи можна написати на номер у Telegram. Успішна перевірка вже оплачує повідомлення
            var ability = await gateway.CheckSendAbilityAsync(phone, ct);

            // 2. Відправка з тим самим request_id — без повторної оплати
            var sent = await gateway.SendVerificationMessageAsync(new SendRequest(
                phone, ability.RequestId, options.CodeLength, options.TtlSeconds,
                verification.Id.ToString(), CallbackUrl(options), options.SenderUsername), ct);

            verification.Channel = Channel.Telegram;
            verification.RequestId = sent.RequestId;
            verification.DeliveryStatus = sent.DeliveryStatus?.Status;
        }
        catch (Exception error) when (CanFallBack(error, ct))
        {
            logger.LogWarning("Telegram недоступний, надсилаємо SMS. {Reason}", error.Message);

            var code = OwnCode.Create(options.CodeLength);
            verification.Channel = Channel.Sms;
            verification.CodeHash = OwnCode.Hash(verification.Id, code);
            await sms.SendAsync(phone, $"Код підтвердження: {code}", ct);
        }

        db.Verifications.Add(verification);
        await db.SaveChangesAsync(ct);

        return Results.Accepted($"/verification/{verification.Id}",
            new { verification.Id, verification.Channel, verification.ExpiresAt });
    }

    // Невірний токен — помилка налаштування: ховати її за SMS не можна
    private static bool CanFallBack(Exception error, CancellationToken ct) => error switch
    {
        GatewayException gateway => gateway.Error != "ACCESS_TOKEN_INVALID",
        HttpRequestException => true,
        OperationCanceledException => !ct.IsCancellationRequested,   // тайм-аут HttpClient
        _ => false
    };

    private static string? CallbackUrl(GatewayOptions options) =>
        string.IsNullOrEmpty(options.PublicUrl) ? null : $"{options.PublicUrl}/webhooks/telegram-gateway";

    private static async Task<IResult> CheckAsync(
        Guid id, CheckRequest request, AppDbContext db, GatewayClient gateway, CancellationToken ct)
    {
        if (request.Code is not { Length: >= 4 and <= 8 } code || !code.All(char.IsAsciiDigit))
            return Results.BadRequest(new { message = "Код складається з 4–8 цифр." });

        // Спробу рахуємо до перевірки й одним UPDATE: паралельні запити не обійдуть ліміт
        var now = DateTime.UtcNow;
        var counted = await db.Verifications
            .Where(v => v.Id == id && v.VerifiedAt == null && v.ExpiresAt > now && v.Attempts < MaxAttempts)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Attempts, v => v.Attempts + 1), ct);

        var verification = await db.Verifications.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id, ct);
        if (verification is null)
            return Results.NotFound();

        if (counted == 0)
            return verification.Attempts >= MaxAttempts
                ? Results.Json(new { message = "Забагато спроб, запросіть новий код." }, statusCode: 429)
                : Results.BadRequest(new { message = "Код недійсний, запросіть новий." });

        var correct = verification.Channel == Channel.Sms
            ? OwnCode.Matches(id, code, verification.CodeHash!)
            : (await gateway.CheckVerificationStatusAsync(verification.RequestId!, code, ct))
                .VerificationStatus?.Status == "code_valid";

        if (!correct)
            return Results.BadRequest(new
            {
                message = "Неправильний код.",
                attemptsLeft = MaxAttempts - verification.Attempts
            });

        // Умова VerifiedAt == null не дає використати код двічі
        var used = await db.Verifications
            .Where(v => v.Id == id && v.VerifiedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.VerifiedAt, now), ct);

        return used == 1
            ? Results.Ok(new { verification.Phone, verified = true })
            : Results.BadRequest(new { message = "Код недійсний, запросіть новий." });
    }

    private static async Task<IResult> GetAsync(Guid id, AppDbContext db, CancellationToken ct) =>
        await db.Verifications.FindAsync([id], ct) is { } v
            ? Results.Ok(new
            {
                v.Id, v.Channel, v.DeliveryStatus, v.Refunded, v.Attempts,
                verified = v.VerifiedAt is not null
            })
            : Results.NotFound();

    private static async Task<IResult> RevokeAsync(
        Guid id, AppDbContext db, GatewayClient gateway, CancellationToken ct)
    {
        var verification = await db.Verifications.FindAsync([id], ct);
        if (verification is null)
            return Results.NotFound();

        // Прочитане повідомлення вже не видалиться, але код ми більше не приймемо
        if (verification.RequestId is not null)
            await gateway.RevokeAsync(verification.RequestId, ct);

        verification.ExpiresAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
