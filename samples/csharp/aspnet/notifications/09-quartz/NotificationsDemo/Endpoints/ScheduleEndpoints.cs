using Quartz;

namespace NotificationsDemo.Endpoints;

public record ScheduleReminderRequest(int UserId, string Message, string? ActionUrl, int DelaySeconds = 5);

public static class ScheduleEndpoints
{
    public static void MapScheduleEndpoints(this WebApplication app)
    {
        app.MapPost("/notifications/schedule", ScheduleReminder);
        app.MapDelete("/notifications/schedule/{triggerName}", CancelReminder);
        app.MapPost("/scheduler/retry-demo", TriggerRetryDemo);
        app.MapGet("/scheduler/triggers", ListTriggers);
    }

    private static async Task<IResult> ScheduleReminder(
        ScheduleReminderRequest request,
        ISchedulerFactory schedulerFactory,
        CancellationToken cancellationToken)
    {
        if (request.DelaySeconds < 1 || request.DelaySeconds > 86400)
            return Results.BadRequest(new { message = "DelaySeconds має бути від 1 до 86400." });

        var scheduler = await schedulerFactory.GetScheduler(cancellationToken);
        var triggerName = $"reminder-{Guid.NewGuid().ToString("N")[..8]}";

        var scheduled = await scheduler.ScheduleJob<Jobs.ReminderNotificationJob, Jobs.ReminderInput>(
            new Jobs.ReminderInput(request.UserId, request.Message, request.ActionUrl),
            TimeSpan.FromSeconds(request.DelaySeconds),
            new OneOffJobOptions
            {
                Name = triggerName,
                Description = $"Нагадування для користувача {request.UserId}"
            },
            cancellationToken);

        return Results.Accepted($"/scheduler/triggers", new
        {
            triggerName = scheduled.TriggerKey.Name,
            triggerGroup = scheduled.TriggerKey.Group,
            fireTimeUtc = scheduled.FirstFireTimeUtc
        });
    }

    private static async Task<IResult> CancelReminder(
        string triggerName,
        ISchedulerFactory schedulerFactory,
        CancellationToken cancellationToken)
    {
        var scheduler = await schedulerFactory.GetScheduler(cancellationToken);
        var removed = await scheduler.UnscheduleJob(
            new TriggerKey(triggerName, nameof(Jobs.ReminderNotificationJob)),
            cancellationToken);

        return removed
            ? Results.Ok(new { message = $"Тригер {triggerName} скасовано." })
            : Results.NotFound(new { message = $"Тригер {triggerName} не знайдено." });
    }

    private static async Task<IResult> TriggerRetryDemo(
        ISchedulerFactory schedulerFactory,
        CancellationToken cancellationToken)
    {
        var scheduler = await schedulerFactory.GetScheduler(cancellationToken);
        var trigger = TriggerBuilder.Create()
            .WithIdentity($"retry-demo-{Guid.NewGuid().ToString("N")[..6]}")
            .ForJob("retry-demo-job")
            .StartNow()
            .WithRetryPolicy(RetryPolicy.Fixed(maxAttempts: 3, delay: TimeSpan.FromSeconds(1)))
            .Build();

        var fireTime = await scheduler.ScheduleJob(trigger, cancellationToken: cancellationToken);
        return Results.Accepted("/scheduler/triggers", new { trigger.Key.Name, fireTimeUtc = fireTime });
    }

    private static async Task<IResult> ListTriggers(
        ISchedulerFactory schedulerFactory,
        CancellationToken cancellationToken)
    {
        var scheduler = await schedulerFactory.GetScheduler(cancellationToken);
        var triggers = await scheduler.QueryTriggers(new TriggerQuery(), cancellationToken);

        return Results.Ok(triggers.Items.Select(t => new
        {
            name = t.Key.Name,
            group = t.Key.Group,
            job = t.JobKey.Name,
            type = t.TriggerType,
            state = t.State.ToString(),
            nextFireTimeUtc = t.NextFireTimeUtc
        }));
    }
}
