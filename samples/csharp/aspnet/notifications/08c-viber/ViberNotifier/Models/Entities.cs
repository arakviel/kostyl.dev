namespace ViberNotifier.Models;

// Порядок значень важливий: статус рухається лише вперед
public enum MessageStatus
{
    Pending,     // чекає на відправку або повтор
    Sent,        // провайдер або Viber прийняв
    Delivered,   // отримано на телефоні
    Seen,        // прочитано
    Failed
}

// Рядок черги: повідомлення через агрегатора або через бота
public class ViberMessage
{
    public int Id { get; set; }
    public required string Channel { get; set; }     // turbosms, alphasms або bot
    public required string Recipient { get; set; }   // номер телефону або Viber user id
    public required string Text { get; set; }
    public string? ButtonText { get; set; }
    public string? ButtonUrl { get; set; }
    public string? SmsText { get; set; }             // запасний текст для SMS

    public MessageStatus Status { get; set; }
    public string? DeliveredVia { get; set; }        // viber або sms
    public int Attempts { get; set; }
    public DateTime NextAttemptAt { get; set; } = DateTime.UtcNow;
    public string RequestId { get; set; } = Guid.NewGuid().ToString("N");
    public string? ProviderMessageId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? LastError { get; set; }
}

// Користувач Viber, який відкрив чат із ботом
public class BotSubscriber
{
    public int Id { get; set; }
    public required string ViberUserId { get; set; }
    public string Name { get; set; } = "";
    public int? UserId { get; set; }        // користувач нашого застосунку після прив'язки
    public bool IsSubscribed { get; set; }  // лише підписаним можна писати
}

// Одноразовий токен у deep link: пов'язує чат із користувачем
public class BotLinkToken
{
    public int Id { get; set; }
    public required string Token { get; set; }
    public int UserId { get; set; }
    public DateTime ExpiresAt { get; set; }
}
