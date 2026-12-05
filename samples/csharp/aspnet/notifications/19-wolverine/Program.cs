using Contracts;
using JasperFx.Core;
using JasperFx.Resources;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.ErrorHandling;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;
using WolverineDemo;

var builder = WebApplication.CreateBuilder(args);

var database = builder.Configuration.GetConnectionString("Db")
    ?? "Host=localhost;Port=5432;Database=wolverine;Username=postgres;Password=dev-only-password";
var rabbitMq = new Uri(builder.Configuration.GetConnectionString("RabbitMq")
    ?? "amqp://guest:guest@localhost:5672");

builder.Host.UseWolverine(opts =>
{
    // Inbox та outbox Wolverine зберігає в окремій схемі тієї самої бази
    opts.PersistMessagesWithPostgresql(database, "wolverine");
    opts.Services.AddDbContextWithWolverineIntegration<AppDbContext>(o => o.UseNpgsql(database));
    opts.UseEntityFrameworkCoreTransactions();
    opts.Policies.AutoApplyTransactions();

    opts.UseRabbitMq(rabbitMq)
        .AutoProvision()      // створити черги, якщо їх немає
        .UseQuorumQueues()
        // повторну доставку вже захищає durable inbox, тому ліміт broker вимикається
        .DeliveryLimitForDurableQuorumQueues(-1);

    // Куди публікувати кожен тип
    opts.PublishMessage<SendEmail>().ToRabbitQueue("send-email").UseDurableOutbox();
    opts.PublishMessage<EmailSent>().ToRabbitQueue("email-sent").UseDurableOutbox();

    // Звідки читати
    if (builder.Configuration.GetValue("Consumers:Enabled", true))
    {
        opts.ListenToRabbitQueue("send-email")
            .UseDurableInbox()
            .PreFetchCount(10)
            .MaximumParallelMessages(5);
        opts.ListenToRabbitQueue("email-sent").UseDurableInbox();
    }

    opts.Policies.OnException<InvalidOperationException>()
        .RetryWithCooldown(200.Milliseconds(), 1.Seconds(), 3.Seconds())
        .Then.MoveToErrorQueue();
});

builder.Host.UseResourceSetupOnStartup(); // таблиці Wolverine і черги під час запуску

builder.Services.AddOpenApi();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapPost("/notifications", async (CreateNotification request,
    IDbContextOutbox<AppDbContext> outbox, CancellationToken ct) =>
{
    var notification = new Notification { Email = request.Email, Message = request.Message };
    outbox.DbContext.Notifications.Add(notification);

    await outbox.PublishAsync(new SendEmail(notification.Id, notification.Email,
        "Нове сповіщення", notification.Message));

    // Одна транзакція для даних і повідомлення, потім відправка в broker
    await outbox.SaveChangesAndFlushMessagesAsync(ct);

    return Results.Accepted($"/notifications/{notification.Id}", new { notification.Id });
});

app.MapGet("/notifications/{id:guid}", async (Guid id, AppDbContext db) =>
    await db.Notifications.FindAsync(id) is { } n ? Results.Ok(n) : Results.NotFound());

app.Run();

public record CreateNotification(string Email, string Message);
