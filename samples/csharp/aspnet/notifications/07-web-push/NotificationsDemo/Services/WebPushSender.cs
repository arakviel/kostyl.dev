using System.Net;
using System.Text.Json;
using Lib.Net.Http.WebPush;
using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Models;

namespace NotificationsDemo.Services;

// Надсилає одну нотифікацію на всі пристрої її власника
public class WebPushSender(AppDbContext db, PushServiceClient client, ILogger<WebPushSender> logger)
{
    public async Task SendAsync(Notification notification, CancellationToken cancellationToken)
    {
        var subscriptions = await db.PushSubscriptions
            .Where(s => s.UserId == notification.UserId)
            .ToListAsync(cancellationToken);

        // Те, що отримає service worker у event.data
        var payload = JsonSerializer.Serialize(new
        {
            id = notification.Id,
            title = notification.Type,
            body = notification.Message,
            url = notification.ActionUrl ?? "/"
        }, JsonSerializerOptions.Web);

        var message = new PushMessage(payload)
        {
            TimeToLive = 24 * 60 * 60,           // скільки секунд тримати для офлайн-браузера
            Urgency = PushMessageUrgency.Normal
        };

        foreach (var stored in subscriptions)
        {
            var subscription = new PushSubscription { Endpoint = stored.Endpoint };
            subscription.SetKey(PushEncryptionKeyName.P256DH, stored.P256DH);
            subscription.SetKey(PushEncryptionKeyName.Auth, stored.Auth);

            try
            {
                await client.RequestPushMessageDeliveryAsync(subscription, message, cancellationToken);
                logger.LogInformation("Push {Id} прийнято для підписки {Subscription}", notification.Id, stored.Id);
            }
            catch (PushServiceClientException ex)
                when (ex.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound)
            {
                // Підписки більше не існує
                db.PushSubscriptions.Remove(stored);
                logger.LogInformation("Підписку {Subscription} видалено: {Status}", stored.Id, (int)ex.StatusCode);
            }
            catch (PushServiceClientException ex)
            {
                logger.LogWarning("Підписка {Subscription}: push service відповів {Status}",
                    stored.Id, (int)ex.StatusCode);
            }
        }
    }
}
