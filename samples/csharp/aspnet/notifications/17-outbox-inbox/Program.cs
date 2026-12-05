using System.Text.Json;
using Messaging;
using Microsoft.EntityFrameworkCore;
using OutboxDemo;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(
    builder.Configuration.GetConnectionString("Db")
    ?? "Host=localhost;Port=5432;Database=outbox;Username=postgres;Password=dev-only-password"));

builder.Services.AddOpenApi();
builder.Services.AddSingleton<RabbitConnection>();
builder.Services.AddSingleton<RabbitPublisher>();
if (builder.Configuration.GetValue("Relay:Enabled", true))
    builder.Services.AddHostedService<OutboxRelay>();
if (builder.Configuration.GetValue("Consumer:Enabled", true))
    builder.Services.AddHostedService<EmailInboxConsumer>();
builder.Services.AddHostedService<OutboxCleanup>();

builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();

app.MapOpenApi();
app.MapScalarApiReference(); // сторінка для запитів: /scalar

app.MapPost("/notifications", async (CreateNotification request, AppDbContext db, CancellationToken ct) =>
{
    await using var transaction = await db.Database.BeginTransactionAsync(ct);

    var notification = new Notification { Email = request.Email, Message = request.Message };
    db.Notifications.Add(notification);
    await db.SaveChangesAsync(ct); // тут з'являється notification.Id

    db.Outbox.Add(ToOutbox(notification));
    await db.SaveChangesAsync(ct);

    await transaction.CommitAsync(ct); // або є обидва рядки, або жодного
    return Results.Accepted($"/notifications/{notification.Id}", new { notification.Id });
});

// Для дослідів: багато повідомлень в outbox одним запитом
app.MapPost("/seed/{count:int}", async (int count, AppDbContext db) =>
{
    for (var i = 1; i <= count; i++)
        db.Outbox.Add(ToOutbox(new Notification { Id = i, Email = $"user{i}@example.com", Message = "тест" }));
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapGet("/stats", async (AppDbContext db) => new
{
    Pending = await db.Outbox.CountAsync(m => m.ProcessedAt == null),
    Sent = await db.Outbox.CountAsync(m => m.ProcessedAt != null),
    Emails = await db.Deliveries.CountAsync(),
    UniqueEmails = await db.Deliveries.Select(d => d.MessageId).Distinct().CountAsync()
});

app.Run();

static OutboxMessage ToOutbox(Notification n)
{
    var id = Guid.CreateVersion7();
    var command = new EmailRequested(id, n.Id, n.Email, "Нове сповіщення", n.Message);
    return new OutboxMessage { Id = id, Payload = JsonSerializer.Serialize(command), CreatedAt = DateTime.UtcNow };
}

public record CreateNotification(string Email, string Message);
