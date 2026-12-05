using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Endpoints;
using NotificationsDemo.Jobs;
using NotificationsDemo.Models;
using NotificationsDemo.Services;
using Quartz;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=notifications.db"));
builder.Services.AddSingleton<NotificationBroadcaster>();

builder.Services.AddQuartz(q =>
{
    q.AddJobType<ReminderNotificationJob>();
    q.AddJob<RetryDemoJob>(j => j
        .WithIdentity("retry-demo-job")
        .StoreDurably());

    // Зберігаємо задачі та історію запусків у SQLite
    q.UsePersistentStore(store =>
    {
        store.UseSqlite("Data Source=quartz.db");
        store.ProvisionSchema();
        store.UseExecutionHistory();
    });

    // Періодична задача за Cron-виразом: щохвилини на 0-й секунді
    q.ScheduleJob<NotificationCleanupJob>(trigger => trigger
        .WithIdentity("cleanup-read-notifications")
        .WithCronSchedule("0 * * * * ?", cron => cron
            .WithMisfireInstruction(CronTriggerMisfireInstruction.DoNothing)));
});

builder.Services.AddQuartzHostedService(options =>
{
    // Під час зупинки застосунок чекає завершення запущених задач
    options.WaitForJobsToComplete = true;
});

builder.Services.AddQuartzDashboard();

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapOpenApi();
app.MapScalarApiReference();
// Лише для локальної перевірки; у production обов'язково додайте .RequireAuthorization()
app.MapQuartzDashboard().AllowAnonymous();
app.MapNotificationEndpoints();
app.MapScheduleEndpoints();

app.Run();
