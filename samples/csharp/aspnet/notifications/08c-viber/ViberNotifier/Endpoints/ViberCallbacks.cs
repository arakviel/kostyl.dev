using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ViberNotifier.Models;
using ViberNotifier.Viber;

namespace ViberNotifier.Endpoints;

// Усі події бота приходять на одну адресу, тип задає поле event
public static class ViberCallbacks
{
    public static void MapViberCallbacks(this WebApplication app) =>
        app.MapPost("/webhooks/viber", Handle);

    private static async Task<IResult> Handle(
        HttpRequest request, AppDbContext db, IOptions<ViberOptions> options, ILoggerFactory loggers)
    {
        using var reader = new StreamReader(request.Body);
        var body = await reader.ReadToEndAsync();

        if (!BotApi.IsValidSignature(body,
                request.Headers["X-Viber-Content-Signature"], options.Value.Bot.AuthToken))
            return Results.Unauthorized();

        var callback = JsonSerializer.Deserialize<ViberCallback>(body, ViberCallback.Json)!;
        loggers.CreateLogger("Viber").LogInformation("Подія {Event}", callback.Event);

        switch (callback.Event)
        {
            case "conversation_started":
                await StartAsync(db, callback);
                break;
            case "subscribed":
                await SubscriberAsync(db, callback.User!, subscribed: true);
                break;
            case "message":
                // Перше повідомлення боту теж підписує користувача
                await SubscriberAsync(db, callback.Sender!, subscribed: true);
                Reply(db, callback.Sender!.Id,
                    $"Отримано: «{callback.Message?.Text}». Сюди надходитимуть сповіщення про замовлення.");
                break;
            case "unsubscribed":
                await db.Subscribers.Where(s => s.ViberUserId == callback.UserId)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsSubscribed, false));
                break;
            case "delivered" or "seen" or "failed":
                // Квитанція могла випередити збереження message_token: 503 просить повторити
                if (!await StatusAsync(db, callback))
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                break;
        }

        await db.SaveChangesAsync();
        return Results.Ok();   // інакше Viber повторить подію
    }

    private static async Task StartAsync(AppDbContext db, ViberCallback callback)
    {
        var subscriber = await SubscriberAsync(db, callback.User!, callback.Subscribed ?? false);

        // context із deep link: прив'язуємо чат до користувача застосунку
        var link = await db.LinkTokens
            .FirstOrDefaultAsync(t => t.Token == callback.Context && t.ExpiresAt > DateTime.UtcNow);
        if (link is not null)
        {
            subscriber.UserId = link.UserId;
            db.LinkTokens.Remove(link);   // токен одноразовий
        }

        // Одне вітальне повідомлення дозволене ще до підписки
        Reply(db, subscriber.ViberUserId,
            "Вітаємо! Напишіть будь-яке повідомлення, щоб отримувати сповіщення.");
    }

    private static async Task<BotSubscriber> SubscriberAsync(AppDbContext db, ViberUser user, bool subscribed)
    {
        var subscriber = await db.Subscribers.FirstOrDefaultAsync(s => s.ViberUserId == user.Id);
        if (subscriber is null)
        {
            subscriber = new BotSubscriber { ViberUserId = user.Id };
            db.Subscribers.Add(subscriber);
        }

        subscriber.Name = user.Name ?? subscriber.Name;
        subscriber.IsSubscribed |= subscribed;
        return subscriber;
    }

    // Відповідь іде в чергу: webhook має відповісти швидко
    private static void Reply(AppDbContext db, string viberUserId, string text) =>
        db.Messages.Add(new ViberMessage { Channel = "bot", Recipient = viberUserId, Text = text });

    private static async Task<bool> StatusAsync(AppDbContext db, ViberCallback callback)
    {
        var id = callback.MessageToken?.ToString();
        var message = await db.Messages
            .FirstOrDefaultAsync(m => m.Channel == "bot" && m.ProviderMessageId == id);
        if (id is null || message is null)
            return false;

        var status = callback.Event switch
        {
            "delivered" => MessageStatus.Delivered,
            "seen" => MessageStatus.Seen,
            _ => MessageStatus.Failed
        };

        // Статус рухається лише вперед: seen не перетворюється назад на delivered
        if (message.Status < status)
        {
            message.Status = status;
            if (status == MessageStatus.Failed)
                message.LastError = callback.Desc;
        }

        return true;
    }

    private record ViberCallback(
        string Event, long? MessageToken, ViberUser? User, ViberUser? Sender, string? UserId,
        ViberText? Message, string? Context, bool? Subscribed, string? Desc)
    {
        public static readonly JsonSerializerOptions Json = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };
    }

    private record ViberUser(string Id, string? Name);
    private record ViberText(string? Type, string? Text);
}
