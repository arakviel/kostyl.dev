using System.Net.WebSockets;
using System.Text;
using WebChat.Models;
using WebChat.Services;

namespace WebChat.Endpoints;

public static class ChatEndpoints
{
    private const int MaxMessageBytes = 64 * 1024;

    public static void MapChatEndpoints(this WebApplication app)
    {
        app.MapGet("/ws", HandleWebSocket);
        app.MapGet("/api/stats", (ConnectionManager mgr) =>
            Results.Ok(new { connectedCount = mgr.ConnectedCount }));
    }

    private static async Task HandleWebSocket(
        HttpContext context,
        ConnectionManager manager,
        string username = "Анонім")
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("Очікується WebSocket-запит");
            return;
        }

        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        var connectionId = manager.AddConnection(webSocket, username);

        await manager.BroadcastAsync(
            ChatMessage.CreateSystem($"{username} приєднався до чату. Онлайн: {manager.ConnectedCount}"));

        try
        {
            await ReceiveLoop(webSocket, username, manager, context.RequestAborted);
        }
        finally
        {
            manager.RemoveConnection(connectionId);
            await manager.BroadcastAsync(
                ChatMessage.CreateSystem($"{username} покинув чат. Онлайн: {manager.ConnectedCount}"));
        }
    }

    private static async Task ReceiveLoop(
        WebSocket webSocket,
        string username,
        ConnectionManager manager,
        CancellationToken cancellationToken)
    {
        var buffer = new byte[4 * 1024];

        while (webSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            WebSocketReceiveResult result;
            using var ms = new MemoryStream();

            do
            {
                result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    if (webSocket.State == WebSocketState.CloseReceived)
                    {
                        await webSocket.CloseAsync(
                            WebSocketCloseStatus.NormalClosure,
                            "Закрито за запитом клієнта",
                            CancellationToken.None);
                    }
                    return;
                }

                if (ms.Length + result.Count > MaxMessageBytes)
                {
                    await webSocket.CloseAsync(
                        WebSocketCloseStatus.MessageTooBig,
                        "Повідомлення перевищує 64 КБ",
                        CancellationToken.None);
                    return;
                }

                ms.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);

            var messageText = Encoding.UTF8.GetString(ms.ToArray()).Trim();
            if (string.IsNullOrEmpty(messageText))
                continue;

            var chatMessage = ChatMessage.CreateChat(username, messageText);
            await manager.BroadcastAsync(chatMessage);
        }
    }
}
