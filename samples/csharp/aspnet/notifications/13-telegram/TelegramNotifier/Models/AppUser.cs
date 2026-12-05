namespace TelegramNotifier.Models;

public class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public long? TelegramChatId { get; set; }

    public bool IsTelegramEnabled { get; set; } = true;
    public bool IsEmailEnabled { get; set; } = true;
    public bool IsPushEnabled { get; set; }
    public bool IsSmsEnabled { get; set; }
}
