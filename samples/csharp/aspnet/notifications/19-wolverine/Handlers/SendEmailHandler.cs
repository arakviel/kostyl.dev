using Contracts;
using Wolverine;

namespace WolverineDemo.Handlers;

// Handler знаходиться за домовленістю: клас *Handler з методом Handle
public static class SendEmailHandler
{
    public static async Task<EmailSent> Handle(SendEmail command, Envelope envelope,
        ILogger logger, CancellationToken ct)
    {
        logger.LogInformation("Лист {Id}: спроба {Attempt}", command.NotificationId, envelope.Attempts);

        await Task.Delay(500, ct); // тут була б відправка через SMTP

        if (command.To.EndsWith("@fail.test"))
            throw new InvalidOperationException("Поштовий сервер відхилив адресу");

        logger.LogInformation("Надіслано лист {Id} на {To}", command.NotificationId, command.To);

        // Повернене значення Wolverine опублікує сам (cascading message)
        return new EmailSent(command.NotificationId, command.To, DateTime.UtcNow);
    }
}
