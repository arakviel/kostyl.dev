using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Shop;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(logger => logger
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System.Net.Http", LogEventLevel.Warning)
    .WriteTo.Console(new RenderedCompactJsonFormatter()));

builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Shop")));

builder.Services.AddHttpClient<PaymentClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["Payment:Url"]!));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<ShopDbContext>(tags: ["ready"]);

var meter = new Meter("Shop.Orders");
var orders = meter.CreateCounter<long>("shop.orders", description: "Замовлення за результатом");

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("shop", serviceVersion: "1.0.0"))
    .WithTracing(tracing => tracing
        .AddSource(Telemetry.SourceName)
        // Перевірки стану та збір метрик у траси не потрапляють.
        .AddAspNetCoreInstrumentation(options => options.Filter = IsBusinessRequest)
        .AddHttpClientInstrumentation()
        .AddNpgsql()
        .AddOtlpExporter())
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter(meter.Name)
        .AddPrometheusExporter());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<ShopDbContext>().Database.EnsureCreatedAsync();
}

// /metrics відповідає лише на порту 9464, який назовні не публікується.
app.UseOpenTelemetryPrometheusScrapingEndpoint(context =>
    context.Request.Path == "/metrics" && context.Connection.LocalPort == 9464);

// live: процес відповідає. ready: є зв'язок із базою.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

app.MapPost("/orders", async (OrderRequest request, ShopDbContext db, PaymentClient payment, ILogger<Program> logger) =>
{
    // using завершує span: саме тоді фіксується його тривалість.
    using (var validation = Telemetry.Source.StartActivity("validate order"))
    {
        validation?.SetTag("order.items", request.Items.Length);
        await Task.Delay(Random.Shared.Next(2, 8));

        if (request.Total <= 0)
        {
            validation?.SetStatus(ActivityStatusCode.Error, "total must be positive");
            return Results.BadRequest();
        }
    }

    var order = new Order { CustomerId = request.CustomerId, Total = request.Total };
    db.Orders.Add(order);
    await db.SaveChangesAsync();

    // Тег на поточному span запиту: за ним трасу можна буде знайти.
    Activity.Current?.SetTag("order.id", order.Id);

    bool paid;
    try
    {
        paid = await payment.ChargeAsync(order.Id, order.Total, request.CardNumber);
    }
    catch (HttpRequestException exception)
    {
        order.Status = "failed";
        await db.SaveChangesAsync();
        orders.Add(1, new KeyValuePair<string, object?>("status", order.Status));
        logger.LogError(exception, "Payment failed for order {OrderId}", order.Id);
        return Results.StatusCode(StatusCodes.Status502BadGateway);
    }

    order.Status = paid ? "paid" : "declined";
    await db.SaveChangesAsync();

    Activity.Current?.AddEvent(new ActivityEvent(paid ? "order paid" : "payment declined"));
    orders.Add(1, new KeyValuePair<string, object?>("status", order.Status));
    logger.LogInformation("Order {OrderId} is {Status}", order.Id, order.Status);

    return paid
        ? Results.Created($"/orders/{order.Id}", new { order.Id })
        : Results.StatusCode(StatusCodes.Status402PaymentRequired);
});

app.Run();

static bool IsBusinessRequest(HttpContext context) =>
    !context.Request.Path.StartsWithSegments("/health") && !context.Request.Path.StartsWithSegments("/metrics");
