using Microsoft.AspNetCore.SignalR;
using WebChat.Models;
using WebChat.Services;

namespace WebChat.Hubs;

public class ChatHub : Hub<IChatClient>
{
    private readonly PresenceTracker _presence;

    public ChatHub(PresenceTracker presence)
    {
        _presence = presence;
    }

    public async Task SendMessage(string username, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        var message = ChatMessage.CreateChat(username, text);
        await Clients.All.ReceiveMessage(message);
    }

    public async Task SendMessageToRoom(string roomName, string username, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        var message = ChatMessage.CreateChat(username, text);
        await Clients.Group(roomName).ReceiveMessage(message);
    }

    public async Task JoinRoom(string roomName, string username)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        await Clients.Group(roomName).ReceiveMessage(
            ChatMessage.CreateSystem($"{username} увійшов до кімнати «{roomName}»"));
    }

    public async Task LeaveRoom(string roomName, string username)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
        await Clients.Group(roomName).ReceiveMessage(
            ChatMessage.CreateSystem($"{username} покинув кімнату «{roomName}»"));
    }

    public override async Task OnConnectedAsync()
    {
        var count = _presence.Add(Context.ConnectionId);
        await Clients.All.ReceiveMessage(
            ChatMessage.CreateSystem($"Новий учасник підключився. Онлайн: {count}"));
        await Clients.All.UserCountChanged(count);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var count = _presence.Remove(Context.ConnectionId);
        await Clients.All.ReceiveMessage(
            ChatMessage.CreateSystem($"Учасник від'єднався. Онлайн: {count}"));
        await Clients.All.UserCountChanged(count);
        await base.OnDisconnectedAsync(exception);
    }
}
