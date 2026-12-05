using Hangfire;
using Hangfire.Storage;
using NotificationsDemo.Services;

namespace NotificationsDemo.Endpoints;

public record UrgentJobRequest(int UserId, string Message);
public record DelayedJobRequest(int UserId, string Message, int DelaySeconds = 5);
public record ReportJobRequest(int UserId, string ReportCode = "monthly-summary");

public static class HangfireEndpoints
{
    public static void MapHangfireEndpoints(this WebApplication app)
    {
        app.MapPost("/jobs/urgent", (UrgentJobRequest request, IBackgroundJobClient jobs) =>
        {
            // Fire-and-forget у чергу "critical"
            var jobId = jobs.Enqueue<INotificationJobService>(
                x => x.SendUrgentNotificationAsync(request.UserId, request.Message));

            return Results.Accepted($"/jobs/{jobId}", new { jobId });
        });

        app.MapPost("/jobs/delayed", (DelayedJobRequest request, IBackgroundJobClient jobs) =>
        {
            if (request.DelaySeconds < 1 || request.DelaySeconds > 86400)
                return Results.BadRequest(new { message = "DelaySeconds має бути від 1 до 86400." });

            var jobId = jobs.Schedule<INotificationJobService>(
                x => x.SendDelayedReminderAsync(request.UserId, request.Message),
                TimeSpan.FromSeconds(request.DelaySeconds));

            return Results.Accepted($"/jobs/{jobId}", new { jobId, request.DelaySeconds });
        });

        app.MapPost("/jobs/pipeline", (ReportJobRequest request, IBackgroundJobClient jobs) =>
        {
            // Крок 1: формуємо звіт; Крок 2: сповіщаємо лише після успішного кроку 1
            var prepareId = jobs.Enqueue<INotificationJobService>(
                x => x.PrepareReportAsync(request.UserId, request.ReportCode));

            var notifyId = jobs.ContinueJobWith<INotificationJobService>(
                prepareId,
                x => x.SendReportReadyAsync(request.UserId, request.ReportCode));

            return Results.Accepted($"/jobs/{notifyId}", new { prepareId, notifyId });
        });

        app.MapPost("/jobs/retry-demo", (IBackgroundJobClient jobs) =>
        {
            var jobId = jobs.Enqueue<INotificationJobService>(
                x => x.SendWithRetryDemoAsync("sms-gateway"));

            return Results.Accepted($"/jobs/{jobId}", new { jobId });
        });

        app.MapGet("/jobs/{jobId}", (string jobId, IMonitoringApi monitoring) =>
        {
            var details = monitoring.JobDetails(jobId);
            if (details is null)
                return Results.NotFound(new { message = $"Задачу {jobId} не знайдено." });

            return Results.Ok(new
            {
                jobId,
                createdAt = details.CreatedAt,
                history = details.History.Select(h => new
                {
                    state = h.StateName,
                    createdAt = h.CreatedAt,
                    reason = h.Reason
                })
            });
        });
    }
}
