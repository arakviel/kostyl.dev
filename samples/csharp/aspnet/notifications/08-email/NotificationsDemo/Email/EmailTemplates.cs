using System.Net;

namespace NotificationsDemo.Email;

public class EmailTemplates(IConfiguration configuration)
{
    public (string Html, string Text) Notification(string userName, string message, string? actionPath)
    {
        // Посилання будується лише з відносного шляху власного сайту
        var link = actionPath is ['/', not '/', ..]
            ? new Uri(new Uri(configuration["PublicUrl"]!), actionPath).AbsoluteUri
            : null;

        var button = link is null ? "" : $"""
            <p><a href="{Encode(link)}"
                  style="display:inline-block;background:#2563eb;color:#ffffff;padding:10px 20px;border-radius:6px;text-decoration:none">
              Переглянути</a></p>
            """;

        // Усе, що прийшло ззовні, екранується
        var html = $"""
            <!DOCTYPE html>
            <html lang="uk">
            <body style="margin:0;padding:24px;background:#f1f5f9;font-family:Arial,sans-serif;color:#0f172a">
              <table role="presentation" width="100%" style="max-width:560px;margin:0 auto;background:#ffffff">
                <tr><td style="padding:28px">
                  <h1 style="font-size:20px;margin:0 0 16px">Нове сповіщення</h1>
                  <p>Вітаємо, {Encode(userName)}!</p>
                  <p style="background:#f8fafc;border-left:4px solid #2563eb;padding:12px 16px">{Encode(message)}</p>
                  {button}
                  <p style="font-size:12px;color:#64748b">Лист надіслано автоматично.</p>
                </td></tr>
              </table>
            </body>
            </html>
            """;

        var text = $"""
            Вітаємо, {userName}!

            {message}
            {(link is null ? "" : $"\nПереглянути: {link}")}
            """;

        return (html, text);
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
