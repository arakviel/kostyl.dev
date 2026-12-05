using Contracts;
using MassTransit;

namespace MassTransitDemo.Consumers;

public class SendEmailConsumer(ILogger<SendEmailConsumer> logger) : IConsumer<SendEmail>
{
    public async Task Consume(ConsumeContext<SendEmail> context)
    {
        var command = context.Message;
        logger.LogInformation("Лист #{Id}: спроба {Attempt}", command.NotificationId, context.GetRetryAttempt() + 1);

        await Task.Delay(500, context.CancellationToken); // тут була б відправка через SMTP

        if (command.To.EndsWith("@fail.test"))
            throw new InvalidOperationException("Поштовий сервер відхилив адресу");

        await context.Publish(new EmailSent(command.NotificationId, command.To, DateTime.UtcNow));
        logger.LogInformation("Надіслано лист #{Id} на {To}", command.NotificationId, command.To);
    }
}

// Налаштування endpoint поруч із consumer
public class SendEmailConsumerDefinition : ConsumerDefinition<SendEmailConsumer>
{
    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpoint,
        IConsumerConfigurator<SendEmailConsumer> consumer, IRegistrationContext context)
    {
        endpoint.PrefetchCount = 10;
        endpoint.ConcurrentMessageLimit = 5;

        // Три повтори в пам'яті; після них повідомлення йде в send-email_error
        endpoint.UseMessageRetry(r => r.Intervals(200, 1000, 3000));

        // Inbox consumer і outbox для повідомлень, які він публікує
        endpoint.UseEntityFrameworkOutbox<AppDbContext>(context);
    }
}
