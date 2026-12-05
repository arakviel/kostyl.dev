using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using TelegramNotifier.Models;

namespace TelegramNotifier.Notifications;

public class TelegramChannel(ITelegramBotClient bot, ILogger<TelegramChannel> logger) : INotificationChannel
{
    public NotificationChannelType ChannelType => NotificationChannelType.Telegram;

    public bool CanSendTo(AppUser user)
        => user.TelegramChatId.HasValue && user.IsTelegramEnabled;

    public async Task<bool> SendAsync(AppUser user, NotificationMessage message, CancellationToken cancellationToken)
    {
        try
        {
            var text = message.TelegramHtml ?? message.TextBody;
            var parseMode = message.TelegramHtml is not null ? ParseMode.Html : ParseMode.None;
            await bot.SendMessage(user.TelegramChatId!.Value, text, parseMode: parseMode, cancellationToken: cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "TelegramChannel: помилка для користувача {UserId}", user.Id);
            return false;
        }
    }
}

public class EmailChannel(ILogger<EmailChannel> logger) : INotificationChannel
{
    public NotificationChannelType ChannelType => NotificationChannelType.Email;

    public bool CanSendTo(AppUser user)
        => !string.IsNullOrWhiteSpace(user.Email) && user.IsEmailEnabled;

    public Task<bool> SendAsync(AppUser user, NotificationMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation("EmailChannel -> {Email}: {Subject}", user.Email, message.Subject);
        return Task.FromResult(true);
    }
}

public class PushChannel(ILogger<PushChannel> logger) : INotificationChannel
{
    public NotificationChannelType ChannelType => NotificationChannelType.WebPush;

    public bool CanSendTo(AppUser user) => user.IsPushEnabled;

    public Task<bool> SendAsync(AppUser user, NotificationMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation("PushChannel -> user {UserId}: {Subject}", user.Id, message.Subject);
        return Task.FromResult(true);
    }
}

public class SmsChannel(ILogger<SmsChannel> logger) : INotificationChannel
{
    public NotificationChannelType ChannelType => NotificationChannelType.Sms;

    public bool CanSendTo(AppUser user)
        => !string.IsNullOrWhiteSpace(user.Phone) && user.IsSmsEnabled;

    public Task<bool> SendAsync(AppUser user, NotificationMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation("SmsChannel -> {Phone}: {Body}", user.Phone, message.TextBody);
        return Task.FromResult(true);
    }
}
