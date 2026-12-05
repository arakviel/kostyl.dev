using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Messaging;

public sealed class EmailConsumer(
    RabbitConnection connection,
    RabbitPublisher publisher,
    IConfiguration configuration,
    ILogger<EmailConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var channel = await ConnectAsync(stoppingToken);
        await using (channel)
        {
            await channel.BasicQosAsync(0, prefetchCount: 10, global: false, stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += (_, args) => HandleAsync(channel, args, stoppingToken);
            await channel.BasicConsumeAsync(Topology.EmailQueue, autoAck: false, consumer, stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }

    // Broker може стартувати пізніше за застосунок, тому перше підключення повторюється
    private async Task<IChannel> ConnectAsync(CancellationToken ct)
    {
        while (true)
        {
            try
            {
                // Скільки повідомлень цей consumer обробляє одночасно (типово 1)
                var options = new CreateChannelOptions(
                    publisherConfirmationsEnabled: false,
                    publisherConfirmationTrackingEnabled: false,
                    consumerDispatchConcurrency: (ushort)Int32.Parse(configuration["Email:Concurrency"] ?? "1"));
                var channel = await (await connection.GetAsync(ct)).CreateChannelAsync(options, ct);
                await Topology.DeclareAsync(channel, ct);
                return channel;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning("RabbitMQ недоступний: {Error}. Повтор за 3 с", ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(3), ct);
            }
        }
    }

    private async Task HandleAsync(IChannel channel, BasicDeliverEventArgs args, CancellationToken ct)
    {
        EmailRequested? message;
        try
        {
            message = JsonSerializer.Deserialize<EmailRequested>(args.Body.Span);
        }
        catch (JsonException ex)
        {
            // Повтор не виправить зіпсоване повідомлення: одразу в DLQ
            logger.LogError("Нечитабельне повідомлення: {Error}", ex.Message);
            await channel.BasicRejectAsync(args.DeliveryTag, requeue: false, ct);
            return;
        }

        try
        {
            await SendEmailAsync(message!, ct);
            await publisher.PublishAsync(Topology.Events, "",
                new EmailSent(message!.MessageId, message.NotificationId, Environment.MachineName, DateTime.UtcNow),
                Guid.CreateVersion7(), mandatory: false, ct);
            await channel.BasicAckAsync(args.DeliveryTag, multiple: false, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Тимчасова помилка: повернути в чергу, ліміт спроб контролює broker
            logger.LogWarning("Лист {Id} не надіслано: {Error}", message!.NotificationId, ex.Message);
            await channel.BasicRejectAsync(args.DeliveryTag, requeue: true, ct);
        }
    }

    private async Task SendEmailAsync(EmailRequested message, CancellationToken ct)
    {
        if (message.To.EndsWith("@fail.test"))
            throw new InvalidOperationException("SMTP: 451 тимчасова помилка");

        await Task.Delay(500, ct); // імітація SMTP
        logger.LogInformation("Надіслано лист #{Id} на {To}", message.NotificationId, message.To);
    }
}
