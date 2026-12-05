using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebChat.Models;

namespace WebChat.Services;

public class ConnectionManager
{
    private readonly ConcurrentDictionary<string, (WebSocket Socket, string Username)> _connections = new();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public string AddConnection(WebSocket socket, string username)
    {
        var connectionId = Guid.NewGuid().ToString("N")[..12];
        _connections[connectionId] = (socket, username);
        return connectionId;
    }

    public void RemoveConnection(string connectionId)
    {
        _connections.TryRemove(connectionId, out _);
    }

    public int ConnectedCount => _connections.Count;

    public async Task BroadcastAsync(ChatMessage message)
    {
        var json = JsonSerializer.Serialize(message, JsonOptions);
        var bytes = Encoding.UTF8.GetBytes(json);
        var segment = new ArraySegment<byte>(bytes);

        var connections = _connections.Values.ToList();

        await Task.WhenAll(connections.Select(async conn =>
        {
            if (conn.Socket.State == WebSocketState.Open)
            {
                try
                {
                    await conn.Socket.SendAsync(segment, WebSocketMessageType.Text, true, CancellationToken.None);
                }
                catch
                {
                    // Не вдалося надіслати — підключення буде прибрано в обробнику
                }
            }
        }));
    }
}
