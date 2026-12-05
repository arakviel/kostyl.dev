using Contracts;
using MassTransit;
using MassTransitDemo;
using MassTransitDemo.Consumers;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(
    builder.Configuration.GetConnectionString("Db")
    ?? "Host=localhost;Port=5432;Database=masstransit;Username=postgres;Password=dev-only-password"));

builder.Services.AddMassTransit(x =>
{
    // false: застосунок лише приймає HTTP і публікує; true: ще й обробляє черги
    if (builder.Configuration.GetValue("Consumers:Enabled", true))
    {
        x.AddConsumer<SendEmailConsumer, SendEmailConsumerDefinition>();
        x.AddConsumer<EmailSentConsumer>();
    }

    // Імена черг: SendEmailConsumer -> send-email
    x.SetKebabCaseEndpointNameFormatter();

    x.AddEntityFrameworkOutbox<AppDbContext>(o =>
    {
        o.UsePostgres();   // як блокувати рядки
        o.UseBusOutbox();  // Publish з endpoint пише в outbox, а не в broker
        o.QueryDelay = TimeSpan.FromSeconds(1);
    });

    x.AddConfigureEndpointsCallback((_, endpoint) =>
    {
        if (endpoint is IRabbitMqReceiveEndpointConfigurator rabbit)
            rabbit.SetQuorumQueue();
    });

    x.UsingRabbitMq((context, bus) =>
    {
        bus.Host(new Uri(builder.Configuration.GetConnectionString("RabbitMq")
            ?? "amqp://guest:guest@localhost:5672"));
        bus.ConfigureEndpoints(context); // черга, exchange і binding для кожного consumer
    });
});

builder.Services.AddOpenApi();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapPost("/notifications", async (CreateNotification request, AppDbContext db,
    IPublishEndpoint publisher, CancellationToken ct) =>
{
    await using var transaction = await db.Database.BeginTransactionAsync(ct);

    var notification = new Notification { Email = request.Email, Message = request.Message };
    db.Notifications.Add(notification);
    await db.SaveChangesAsync(ct);

    await publisher.Publish(new SendEmail(notification.Id, notification.Email,
        "Нове сповіщення", notification.Message), ct);

    await db.SaveChangesAsync(ct); // рядок outbox
    await transaction.CommitAsync(ct);

    return Results.Accepted($"/notifications/{notification.Id}", new { notification.Id });
});

app.MapGet("/notifications/{id:int}", async (int id, AppDbContext db) =>
    await db.Notifications.FindAsync(id) is { } n ? Results.Ok(n) : Results.NotFound());

app.Run();

public record CreateNotification(string Email, string Message);
