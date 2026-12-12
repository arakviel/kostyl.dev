namespace CodeVerifier.Models;

public enum Channel { Telegram, Sms }

public class PhoneVerification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Phone { get; set; }
    public Channel Channel { get; set; }

    public string? RequestId { get; set; }     // Telegram: код знає і перевіряє Gateway
    public string? CodeHash { get; set; }      // SMS: код створили ми, зберігаємо лише хеш

    public string? DeliveryStatus { get; set; }
    public bool Refunded { get; set; }
    public int Attempts { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
}
