namespace SmsNotifier.Models;

public enum SmsStatus
{
    Pending,     // чекає на відправку або повтор
    Sent,        // провайдер прийняв
    Delivered,   // телефон отримав (звіт про доставку)
    Failed       // відправити або доставити не вдалося
}

// Рядок черги SMS. Переживає перезапуск застосунку
public class OutgoingSms
{
    public int Id { get; set; }
    public required string Phone { get; set; }      // E.164: +380501234567
    public required string Text { get; set; }
    public required string Provider { get; set; }   // turbosms, alphasms або twilio
    public int Segments { get; set; }

    public SmsStatus Status { get; set; }
    public int Attempts { get; set; }
    public DateTime NextAttemptAt { get; set; } = DateTime.UtcNow;

    // Ідентифікатор запиту: за ним провайдер відрізняє повтор від нового повідомлення
    public string RequestId { get; set; } = Guid.NewGuid().ToString("N");
    public string? ProviderMessageId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public string? LastError { get; set; }
}
