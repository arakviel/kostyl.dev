namespace NotificationsDemo.Email;

public record EmailMessage(
    string To,
    string ToName,
    string Subject,
    string Html,
    string Text,
    string MessageId,
    string? UnsubscribeUrl = null);   // для розсилок, не для транзакційних листів

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
