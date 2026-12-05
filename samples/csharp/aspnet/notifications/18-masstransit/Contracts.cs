namespace Contracts;

// Команда: надіслати лист
public record SendEmail(int NotificationId, string To, string Subject, string Body);

// Подія: лист надіслано
public record EmailSent(int NotificationId, string To, DateTime SentAt);
