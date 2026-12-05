namespace WebChat.Models;

public enum MessageType
{
    Chat,
    System,
    Error
}

public record ChatMessage(
    string Id,
    string Username,
    string Text,
    MessageType Type,
    DateTime Timestamp
)
{
    public static ChatMessage CreateSystem(string text) => new(
        Id: Guid.NewGuid().ToString("N")[..8],
        Username: "System",
        Text: text,
        Type: MessageType.System,
        Timestamp: DateTime.UtcNow
    );

    public static ChatMessage CreateChat(string username, string text) => new(
        Id: Guid.NewGuid().ToString("N")[..8],
        Username: username,
        Text: text,
        Type: MessageType.Chat,
        Timestamp: DateTime.UtcNow
    );
}
