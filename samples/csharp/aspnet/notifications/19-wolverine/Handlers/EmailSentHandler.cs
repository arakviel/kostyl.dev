using Contracts;

namespace WolverineDemo.Handlers;

public static class EmailSentHandler
{
    // SaveChangesAsync не викликається: це робить транзакційна middleware
    public static async Task Handle(EmailSent message, AppDbContext db, CancellationToken ct)
    {
        var notification = await db.Notifications.FindAsync([message.NotificationId], ct);
        if (notification is not null)
            notification.EmailSentAt = message.SentAt;
    }
}
