using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ViberNotifier.Models;
using ViberNotifier.Viber;

namespace ViberNotifier.Endpoints;

public record BotNotifyRequest(int UserId, string Text, string? ButtonText, string? ButtonUrl);

public static class BotEndpoints
{
    public static void MapBotEndpoints(this WebApplication app)
    {
        // Одноразово після запуску: кажемо Viber, куди слати події
        app.MapPost("/viber/bot/webhook-registration",
            async (BotApi api, IOptions<ViberOptions> options, CancellationToken ct) =>
                await api.SetWebhookAsync($"{options.Value.PublicUrl}/webhooks/viber", ct));

        // Посилання, за яким користувач нашого застосунку відкриває чат із ботом
        app.MapGet("/viber/bot/link", async (int userId, AppDbContext db, IOptions<ViberOptions> options) =>
        {
            var token = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
            db.LinkTokens.Add(new BotLinkToken
            {
                Token = token, UserId = userId, ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            });
            await db.SaveChangesAsync();

            return new { link = $"viber://pa?chatURI={options.Value.Bot.Uri}&context={token}", context = token };
        });

        app.MapPost("/viber/bot/notify", async (BotNotifyRequest request, AppDbContext db) =>
        {
            var subscriber = await db.Subscribers
                .FirstOrDefaultAsync(s => s.UserId == request.UserId && s.IsSubscribed);

            // Бот не може написати першим тому, хто не підписався
            if (subscriber is null)
                return Results.Conflict(new { message = "Користувач не підписаний на бота." });

            var message = new ViberMessage
            {
                Channel = "bot", Recipient = subscriber.ViberUserId, Text = request.Text,
                ButtonText = request.ButtonText, ButtonUrl = request.ButtonUrl
            };
            db.Messages.Add(message);
            await db.SaveChangesAsync();

            return Results.Accepted($"/viber/messages/{message.Id}", message);
        });

        app.MapGet("/viber/bot/subscribers", async (AppDbContext db) =>
            await db.Subscribers.AsNoTracking().ToListAsync());
    }
}
