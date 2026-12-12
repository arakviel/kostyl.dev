using Microsoft.EntityFrameworkCore;
using ViberNotifier.Models;
using ViberNotifier.Viber;

namespace ViberNotifier.Endpoints;

public record BusinessRequest(
    string Phone, string Text, string? ButtonText, string? ButtonUrl, string? SmsText, string? Provider);

// Business Messages: пишемо на номер телефону, підписка не потрібна
public static class BusinessEndpoints
{
    public static void MapBusinessEndpoints(this WebApplication app)
    {
        app.MapPost("/viber/business", async (BusinessRequest request, AppDbContext db) =>
        {
            if (!UaPhone.TryNormalize(request.Phone, out var phone))
                return Results.BadRequest(new { message = "Очікується український номер: +380XXXXXXXXX." });

            var provider = request.Provider ?? "turbosms";
            if (provider is not ("turbosms" or "alphasms"))
                return Results.BadRequest(new { message = $"Невідомий провайдер: {provider}." });

            if (request.Text is not { Length: > 0 and <= 1000 })
                return Results.BadRequest(new { message = "Текст Viber: від 1 до 1000 символів." });

            if ((request.ButtonText is null) != (request.ButtonUrl is null) || request.ButtonText?.Length > 30)
                return Results.BadRequest(new { message = "Кнопка: і напис (до 30 символів), і адреса." });

            var message = new ViberMessage
            {
                Channel = provider, Recipient = phone, Text = request.Text,
                ButtonText = request.ButtonText, ButtonUrl = request.ButtonUrl, SmsText = request.SmsText
            };
            db.Messages.Add(message);
            await db.SaveChangesAsync();

            return Results.Accepted($"/viber/messages/{message.Id}", message);
        });

        app.MapGet("/viber/messages", async (AppDbContext db) =>
            await db.Messages.AsNoTracking().OrderBy(m => m.Id).ToListAsync());
        app.MapGet("/viber/messages/{id:int}", async (int id, AppDbContext db) =>
            await db.Messages.FindAsync(id) is { } m ? Results.Ok(m) : Results.NotFound());
    }
}
