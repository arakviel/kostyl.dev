using System.Text.Json;
using RabbitMQ.Client;

namespace Messaging;

public sealed class RabbitPublisher(RabbitConnection connection) : IAsyncDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IChannel? _channel;

    public async Task PublishAsync<T>(string exchange, string routingKey, T message, Guid messageId,
        bool mandatory, CancellationToken ct = default)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(message);
        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            MessageId = messageId.ToString(),
            Type = typeof(T).Name
        };

        // Один channel не можна використовувати одночасно з кількох запитів
        await _gate.WaitAsync(ct);
        try
        {
            if (_channel is not { IsOpen: true })
            {
                var options = new CreateChannelOptions(
                    publisherConfirmationsEnabled: true,
                    publisherConfirmationTrackingEnabled: true);
                _channel = await (await connection.GetAsync(ct)).CreateChannelAsync(options, ct);
                await Topology.DeclareAsync(_channel, ct);
            }

            await _channel.BasicPublishAsync(exchange, routingKey, mandatory, properties, body, ct);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null) await _channel.DisposeAsync();
    }
}
