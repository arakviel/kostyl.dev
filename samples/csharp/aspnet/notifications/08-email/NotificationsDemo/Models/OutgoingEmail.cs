namespace NotificationsDemo.Models;

public enum EmailStatus { Pending, Sent, Failed }

// Рядок черги листів. Переживає перезапуск застосунку
public class OutgoingEmail
{
    public int Id { get; set; }
    public string To { get; set; } = "";
    public string ToName { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Html { get; set; } = "";
    public string Text { get; set; } = "";
    public string MessageId { get; set; } = "";

    public EmailStatus Status { get; set; }
    public int Attempts { get; set; }
    public DateTime NextAttemptAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentAt { get; set; }
    public string? LastError { get; set; }
}

public record SendNotificationRequest(int UserId, string Email, string UserName, string Message, string? ActionUrl);
