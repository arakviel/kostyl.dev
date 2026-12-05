namespace NotificationsDemo.Models;

// Сутність представляє один рядок у таблиці Notifications
public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ActionUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // null: push ще не відправлявся
    public DateTime? PushedAt { get; set; }
}
