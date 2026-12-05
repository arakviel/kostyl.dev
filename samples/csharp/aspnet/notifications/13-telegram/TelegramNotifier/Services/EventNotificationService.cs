using System.Net;
using TelegramNotifier.Notifications;

namespace TelegramNotifier.Services;

public class EventNotificationService(ChannelDispatcher dispatcher)
{
    public Task<DispatchResult> NotifyPaymentAsync(int userId, decimal amount, string orderId, CancellationToken ct)
    {
        var message = new NotificationMessage
        {
            Subject = $"Підтвердження оплати #{orderId}",
            TextBody = $"Оплата {amount:0.00} грн підтверджена. Замовлення #{orderId}.",
            TelegramHtml = $"""
                <b>Оплата підтверджена</b>
                Сума: <b>{amount:0.00} грн</b>
                Замовлення: <code>{WebUtility.HtmlEncode(orderId)}</code>
                """,
            Priority = NotificationPriority.Critical
        };

        return dispatcher.DispatchAsync(userId, message, DispatchStrategy.PriorityFirst, ct);
    }
}
