using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Endpoints;
using NotificationsDemo.Models;
using NotificationsDemo.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=notifications.db"));
builder.Services.AddSingleton<NotificationBroadcaster>();
builder.Services.AddSingleton<IBackgroundTaskQueue>(new BackgroundTaskQueue(capacity: 100));

builder.Services.AddHostedService<StartupReporter>();
builder.Services.AddHostedService<NotificationSimulator>();
builder.Services.AddHostedService<NotificationCleanupService>();
builder.Services.AddHostedService<QueuedHostedService>();

// Скільки чекати фонові сервіси під час зупинки
builder.Services.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromSeconds(20));

builder.Services.AddOpenApi();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

var app = builder.Build();

// Міграції виконуються до старту hosted services, бо ті звертаються до таблиць
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapNotificationEndpoints();
app.MapBulkEndpoints();

app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
