using Contracts;
using MassTransit;

namespace MassTransitDemo.Consumers;

// Підписник на подію: позначає нотифікацію відправленою
public class EmailSentConsumer(AppDbContext db) : IConsumer<EmailSent>
{
    public async Task Consume(ConsumeContext<EmailSent> context)
    {
        var notification = await db.Notifications.FindAsync(
            [context.Message.NotificationId], context.CancellationToken);
        if (notification is null) return;

        notification.EmailSentAt = context.Message.SentAt;
        await db.SaveChangesAsync(context.CancellationToken);
    }
}
