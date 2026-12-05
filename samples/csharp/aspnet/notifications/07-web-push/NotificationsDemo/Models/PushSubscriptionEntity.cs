namespace NotificationsDemo.Models;

// Одна підписка = один браузер на одному пристрої. У користувача їх може бути кілька
public class PushSubscriptionEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Endpoint { get; set; } = string.Empty; // адреса в push service
    public string P256DH { get; set; } = string.Empty;   // публічний ключ браузера
    public string Auth { get; set; } = string.Empty;     // секрет підписки, 16 байтів
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record SubscribeRequest(int UserId, string Endpoint, string P256DH, string Auth);

public record UnsubscribeRequest(string Endpoint);
