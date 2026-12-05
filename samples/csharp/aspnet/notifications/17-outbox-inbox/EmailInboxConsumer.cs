using System.Text.Json;
using Messaging;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OutboxDemo;

public sealed class EmailInboxConsumer(
    RabbitConnection connection,
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger<EmailInboxConsumer> logger) : BackgroundService
{
    private const string Name = "email";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await (await connection.GetAsync(stoppingToken))
            .CreateChannelAsync(cancellationToken: stoppingToken);
        await Topology.DeclareAsync(channel, stoppingToken);
        await channel.BasicQosAsync(0, 10, false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, args) =>
        {
            var command = JsonSerializer.Deserialize<EmailRequested>(args.Body.Span)!;
            var messageId = Guid.Parse(args.BasicProperties.MessageId!);

            await HandleAsync(command, messageId, stoppingToken);
            await channel.BasicAckAsync(args.DeliveryTag, false, stoppingToken);
        };
        await channel.BasicConsumeAsync(Topology.EmailQueue, autoAck: false, consumer, stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task HandleAsync(EmailRequested command, Guid messageId, CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        if (configuration.GetValue("Consumer:Inbox", true))
        {
            // 1 рядок вставлено — повідомлення нове; 0 — уже оброблене
            var inserted = await db.Database.ExecuteSqlAsync($"""
                INSERT INTO inbox ("MessageId", "Consumer", "ProcessedAt")
                VALUES ({messageId}, {Name}, now())
                ON CONFLICT DO NOTHING
                """, ct);

            if (inserted == 0)
            {
                logger.LogWarning("Дубль {MessageId} пропущено", messageId);
                return;
            }
        }

        db.Deliveries.Add(new EmailDelivery { MessageId = messageId, To = command.To });
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct); // позначка inbox і результат фіксуються разом
    }
}
