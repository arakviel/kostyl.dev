using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmsNotifier.Models;
using SmsNotifier.Sms;

namespace SmsNotifier.Endpoints;

public record SendSmsRequest(string Phone, string Text, string? Provider);
public record PreviewRequest(string Text);

public static class SmsEndpoints
{
    private static readonly string[] Providers = ["turbosms", "alphasms", "twilio"];

    public static void MapSmsEndpoints(this WebApplication app)
    {
        app.MapPost("/sms/preview", (PreviewRequest request) => SmsText.Analyze(request.Text));
        app.MapPost("/sms", Create);
        app.MapGet("/sms", async (AppDbContext db) =>
            await db.Messages.AsNoTracking().OrderBy(s => s.Id).ToListAsync());
        app.MapGet("/sms/{id:int}", async (int id, AppDbContext db) =>
            await db.Messages.FindAsync(id) is { } sms ? Results.Ok(sms) : Results.NotFound());
    }

    private static async Task<IResult> Create(
        SendSmsRequest request, AppDbContext db,
        PartitionedRateLimiter<string> limiter, IOptions<SmsOptions> options)
    {
        if (!UaPhone.TryNormalize(request.Phone, out var phone))
            return Results.BadRequest(new { message = "Очікується український номер: +380XXXXXXXXX." });

        var provider = request.Provider ?? options.Value.DefaultProvider;
        if (!Providers.Contains(provider))
            return Results.BadRequest(new { message = $"Невідомий провайдер: {provider}." });

        if (string.IsNullOrWhiteSpace(request.Text))
            return Results.BadRequest(new { message = "Порожній текст." });

        var info = SmsText.Analyze(request.Text);
        if (info.Segments > 5)   // кожна частина тарифікується окремо
            return Results.BadRequest(new { message = $"Задовгий текст: {info.Segments} SMS." });

        // Ліміт на номер захищає баланс і отримувача
        using var lease = limiter.AttemptAcquire(phone);
        if (!lease.IsAcquired)
            return Results.StatusCode(StatusCodes.Status429TooManyRequests);

        var sms = new OutgoingSms
        {
            Phone = phone, Text = request.Text, Provider = provider, Segments = info.Segments
        };
        db.Messages.Add(sms);
        await db.SaveChangesAsync();

        return Results.Accepted($"/sms/{sms.Id}", sms);
    }
}
