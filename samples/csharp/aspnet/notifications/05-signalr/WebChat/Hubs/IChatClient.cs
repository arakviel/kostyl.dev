using WebChat.Models;

namespace WebChat.Hubs;

public interface IChatClient
{
    Task ReceiveMessage(ChatMessage message);
    Task UserCountChanged(int count);
}
