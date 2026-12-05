using Hangfire;
using Microsoft.EntityFrameworkCore;
using TelegramNotifier.Data;
using TelegramNotifier.Services;

namespace TelegramNotifier.Endpoints;

public record SendTelegramRequest(int UserId, string Text, bool UseHtml = false);
public record PaymentNoticeRequest(int UserId, decimal Amount, string OrderId);

public static class NotificationEndpoints
{
    public static void MapNotificationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/notifications/telegram/single", async (
            SendTelegramRequest request,
            IBackgroundJobClient jobs,
            AppDbContext db) =>
        {
            var user = await db.Users
                .Where(u => u.Id == request.UserId && u.TelegramChatId != null && u.IsTelegramEnabled)
                .FirstOrDefaultAsync();

            if (user is null)
                return Results.NotFound(new { error = "Користувач або активний Telegram-чат не знайдено." });

            var jobId = jobs.Enqueue<ITelegramNotificationService>(
                x => x.SendMessageAsync(user.TelegramChatId!.Value, request.Text, request.UseHtml));

            return Results.Accepted($"/hangfire/jobs/details/{jobId}", new { jobId });
        });

        app.MapPost("/notifications/payment-dispatch", async (
            PaymentNoticeRequest request,
            EventNotificationService events,
            CancellationToken ct) =>
        {
            var result = await events.NotifyPaymentAsync(request.UserId, request.Amount, request.OrderId, ct);
            return Results.Ok(result);
        });

        app.MapGet("/users", async (AppDbContext db) =>
            Results.Ok(await db.Users.OrderBy(u => u.Id).Take(30).ToListAsync()));
    }
}
