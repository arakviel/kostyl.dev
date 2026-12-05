using Contracts;
using MassTransit;
using MassTransitSaga;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(
    builder.Configuration.GetConnectionString("Db")
    ?? "Host=localhost;Port=5432;Database=saga;Username=postgres;Password=dev-only-password"));

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    x.AddSagaStateMachine<PurchaseStateMachine, PurchaseState>()
        .EntityFrameworkRepository(r =>
        {
            r.ExistingDbContext<AppDbContext>();
            r.UsePostgres();
            r.ConcurrencyMode = ConcurrencyMode.Pessimistic; // рядок saga блокується на час обробки
        });

    x.AddConsumer<ChargePaymentConsumer>();
    x.AddConsumer<RefundPaymentConsumer>();
    x.AddConsumer<SendReceiptConsumer>();
    // false імітує недоступний сервіс доступу: його черга лише накопичує команди
    if (builder.Configuration.GetValue("Access:Enabled", true))
        x.AddConsumer<GrantAccessConsumer>();

    x.AddEntityFrameworkOutbox<AppDbContext>(o =>
    {
        o.UsePostgres();
        o.UseBusOutbox();
        o.QueryDelay = TimeSpan.FromSeconds(1);
    });

    // Кожен endpoint: quorum queue, повтори, inbox та outbox
    x.AddConfigureEndpointsCallback((context, _, endpoint) =>
    {
        if (endpoint is IRabbitMqReceiveEndpointConfigurator rabbit)
            rabbit.SetQuorumQueue();
        endpoint.UseMessageRetry(r => r.Intervals(100, 500, 1000));
        endpoint.UseEntityFrameworkOutbox<AppDbContext>(context);
    });

    x.UsingRabbitMq((context, bus) =>
    {
        bus.Host(new Uri(builder.Configuration.GetConnectionString("RabbitMq")
            ?? "amqp://guest:guest@localhost:5672"));
        bus.ConfigureEndpoints(context);
    });
});

builder.Services.AddOpenApi();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapPost("/purchases", async (CreatePurchase request, AppDbContext db,
    IPublishEndpoint publisher, CancellationToken ct) =>
{
    var orderId = NewId.NextGuid();
    await publisher.Publish(new PurchaseStarted(orderId, request.Email, request.Course, request.Amount), ct);
    await db.SaveChangesAsync(ct); // bus outbox

    return Results.Accepted($"/purchases/{orderId}", new { orderId });
});

app.MapGet("/purchases/{id:guid}", async (Guid id, AppDbContext db) =>
    await db.Purchases.FindAsync(id) is { } p
        ? Results.Ok(new { p.CorrelationId, p.CurrentState, p.Course, p.Amount, p.FailureReason })
        : Results.NotFound());

app.Run();

public record CreatePurchase(string Email, string Course, decimal Amount);
