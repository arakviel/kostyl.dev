using System.Text.Json;
using Messaging;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Api;

public class NotificationHub : Hub;

// Слухає події від worker, оновлює базу і повідомляє браузери
public sealed class EmailSentListener(
    RabbitConnection connection,
    IServiceScopeFactory scopes,
    IHubContext<NotificationHub> hub,
    ILogger<EmailSentListener> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await (await connection.GetAsync(stoppingToken))
            .CreateChannelAsync(cancellationToken: stoppingToken);
        await Topology.DeclareAsync(channel, stoppingToken);

        // Тимчасова черга з унікальним ім'ям: кожен екземпляр API отримує свою копію події
        var queue = (await channel.QueueDeclareAsync(cancellationToken: stoppingToken)).QueueName;
        await channel.QueueBindAsync(queue, Topology.Events, "", cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, args) =>
        {
            var sent = JsonSerializer.Deserialize<EmailSent>(args.Body.Span)!;

            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Notifications
                .Where(n => n.Id == sent.NotificationId)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.EmailSentAt, sent.SentAt), stoppingToken);

            await hub.Clients.All.SendAsync("emailSent", sent, stoppingToken);
            logger.LogInformation("Лист #{Id} надіслав {Worker}", sent.NotificationId, sent.SentBy);
        };
        await channel.BasicConsumeAsync(queue, autoAck: true, consumer, stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
