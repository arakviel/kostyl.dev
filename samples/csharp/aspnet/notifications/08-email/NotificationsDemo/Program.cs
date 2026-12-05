using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Email;
using NotificationsDemo.Endpoints;
using NotificationsDemo.Models;
using NotificationsDemo.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=notifications.db"));
builder.Services.AddSingleton<NotificationBroadcaster>();

// Помилка в налаштуваннях пошти зупиняє запуск, а не першу відправку
builder.Services.AddOptions<EmailOptions>()
    .BindConfiguration("Email")
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddSingleton<EmailTemplates>();
builder.Services.AddHostedService<EmailDeliveryService>();

builder.Services.AddOpenApi();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapNotificationEndpoints();
app.MapEmailEndpoints();

app.Run();
