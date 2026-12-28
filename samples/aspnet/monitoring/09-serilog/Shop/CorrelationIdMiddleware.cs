using System.Diagnostics;
using Serilog.Context;

namespace Shop;

/// <summary>
/// Додає CorrelationId до всіх записів одного запиту. Бере його з заголовка X-Correlation-Id,
/// а якщо клієнт нічого не надіслав, то з TraceId поточного запиту.
/// </summary>
public class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string Header = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var supplied = context.Request.Headers[Header].ToString();

        // Значення приходить ззовні, тому приймаємо лише коротке й без сторонніх символів.
        var correlationId = supplied.Length is > 0 and <= 64 && supplied.All(c => char.IsAsciiLetterOrDigit(c) || c == '-')
            ? supplied
            : Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

        context.Response.Headers[Header] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }
}
