using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Endpoints;
using NotificationsDemo.Infrastructure;
using NotificationsDemo.Models;
using NotificationsDemo.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не задано рядок підключення DefaultConnection.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddSingleton<NotificationBroadcaster>();
builder.Services.AddScoped<INotificationJobService, NotificationJobService>();

// Реєстрація Hangfire Storage у PostgreSQL
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString)));

// Фонові воркери Hangfire із пріоритетом черг
builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = Environment.ProcessorCount * 2;
    options.Queues = ["critical", "default", "low"];
});

// Доступ до статистики та історії задач через DI
builder.Services.AddSingleton(_ => JobStorage.Current.GetMonitoringApi());

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    // Періодична задача за Cron-виразом: щодня о 03:00 UTC
    var recurringJobs = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    recurringJobs.AddOrUpdate<INotificationJobService>(
        "cleanup-old-notifications",
        x => x.CleanupOldNotificationsAsync(CancellationToken.None),
        "0 3 * * *",
        new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });
}

app.MapOpenApi();
app.MapScalarApiReference();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    // У production обов'язково використовуйте фільтр авторизації
    Authorization = app.Environment.IsDevelopment() ? [] : [new RoleBasedDashboardAuthFilter()]
});

app.MapNotificationEndpoints();
app.MapHangfireEndpoints();

app.Run();
