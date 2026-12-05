namespace Contracts;

// Команда: надіслати лист
public record SendEmail(Guid NotificationId, string To, string Subject, string Body);

// Подія: лист надіслано
public record EmailSent(Guid NotificationId, string To, DateTime SentAt);
