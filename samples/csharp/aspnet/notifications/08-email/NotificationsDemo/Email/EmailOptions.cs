using System.ComponentModel.DataAnnotations;
using MailKit.Security;

namespace NotificationsDemo.Email;

public class EmailOptions
{
    [Required] public string Host { get; set; } = "";
    [Range(1, 65535)] public int Port { get; set; } = 587;
    public SecureSocketOptions Security { get; set; } = SecureSocketOptions.StartTls;
    public string? Username { get; set; }
    public string? Password { get; set; }
    [Required, EmailAddress] public string FromAddress { get; set; } = "";
    public string FromName { get; set; } = "";

    // Паузи перед повторами, у секундах. Скільки значень, стільки повторів
    public int[] RetryDelaysSeconds { get; set; } = [];
}
