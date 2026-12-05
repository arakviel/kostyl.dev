namespace Messaging;

// Повідомлення містить усе, що потрібно worker: він не читає базу API
public record EmailRequested(Guid MessageId, int NotificationId, string To, string Subject, string Body);

public record EmailSent(Guid MessageId, int NotificationId, string SentBy, DateTime SentAt);
