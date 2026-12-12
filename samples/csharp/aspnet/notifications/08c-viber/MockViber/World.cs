using System.Collections.Concurrent;

// Стан імітації: чат користувача з ботом і повідомлення, прийняті агрегаторами
public record ChatEntry(bool FromBot, string Text, string? ButtonText, string? ButtonUrl)
{
    public DateTime At { get; } = DateTime.Now;
    public string Note { get; set; } = "";
}

public record BusinessEntry(string Provider, string Phone, string Text, string? ButtonText, string Id)
{
    public DateTime At { get; } = DateTime.Now;
    public string Channel { get; set; } = "viber";
    public string Shown { get; set; } = "";   // що саме побачив отримувач
    public string Status { get; set; } = "прийнято";
}

public class World
{
    public const string UserId = "Q1wZrT0mcUmCnB5nG0qKsA==";
    public const string UserName = "Олена";

    public string? WebhookUrl { get; set; }
    public bool Subscribed { get; set; }
    public bool WelcomeAllowed { get; set; }   // одне повідомлення після conversation_started

    public ConcurrentQueue<ChatEntry> Chat { get; } = new();
    public ConcurrentQueue<BusinessEntry> Business { get; } = new();

    private readonly ConcurrentDictionary<string, int> _attempts = new();
    private long _token = 5_900_000_000_000_000_000;

    public long NextToken() => Interlocked.Increment(ref _token);

    public int NextAttempt(string key) => _attempts.AddOrUpdate(key, 1, (_, n) => n + 1);

    public void Clear()
    {
        Subscribed = WelcomeAllowed = false;
        Chat.Clear();
        Business.Clear();
        _attempts.Clear();
    }
}
