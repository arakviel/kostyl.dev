using Api;
using Messaging;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(
    builder.Configuration.GetConnectionString("Db") ?? "Data Source=notifications.db"));
builder.Services.AddSignalR();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<RabbitConnection>();
builder.Services.AddSingleton<RabbitPublisher>();
builder.Services.AddHostedService<EmailSentListener>();

// true: листи надсилає сам API (етап 1); false: окремий worker (етап 2)
if (builder.Configuration.GetValue("Email:ConsumeInProcess", false))
    builder.Services.AddHostedService<EmailConsumer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();

app.MapHub<NotificationHub>("/hubs/notifications");
app.MapOpenApi();
app.MapScalarApiReference(); // сторінка для запитів: /scalar

app.MapPost("/notifications", async (CreateNotification request, AppDbContext db,
    RabbitPublisher publisher, CancellationToken ct) =>
{
    var notification = new Notification { Email = request.Email, Message = request.Message };
    db.Notifications.Add(notification);
    await db.SaveChangesAsync(ct);

    var messageId = Guid.CreateVersion7();
    await publisher.PublishAsync(Topology.Commands, Topology.EmailKey,
        new EmailRequested(messageId, notification.Id, notification.Email, "Нове сповіщення", notification.Message),
        messageId, mandatory: true, ct);

    return Results.Accepted($"/notifications/{notification.Id}", new { notification.Id });
});

app.MapGet("/notifications/{id:int}", async (int id, AppDbContext db) =>
    await db.Notifications.FindAsync(id) is { } n ? Results.Ok(n) : Results.NotFound());

app.Run();

public record CreateNotification(string Email, string Message);
