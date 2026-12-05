using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Messaging;

// Одне з'єднання на весь застосунок (реєструється як Singleton)
public sealed class RabbitConnection(IConfiguration configuration, ILogger<RabbitConnection> logger)
    : IAsyncDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IConnection? _connection;

    public async Task<IConnection> GetAsync(CancellationToken ct = default)
    {
        if (_connection is not null) return _connection;

        await _gate.WaitAsync(ct);
        try
        {
            if (_connection is not null) return _connection;

            var factory = new ConnectionFactory
            {
                Uri = new Uri(configuration.GetConnectionString("RabbitMq")
                              ?? "amqp://guest:guest@localhost:5672"),
                ClientProvidedName = AppDomain.CurrentDomain.FriendlyName
            };

            _connection = await factory.CreateConnectionAsync(ct);
            logger.LogInformation("З'єднання з RabbitMQ встановлено");
            return _connection;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null) await _connection.DisposeAsync();
    }
}
