using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using Shop;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<OrderQueue>();
builder.Services.AddSingleton<OrderMetrics>();
builder.Services.AddHostedService<OrderWorker>();

// /metrics відповідає лише на цьому порту. Назовні він не публікується.
var metricsPort = builder.Configuration.GetValue("Metrics:Port", 9464);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("shop", serviceVersion: "1.0.0"))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()     // HTTP-запити, Kestrel, маршрутизація
        .AddRuntimeInstrumentation()        // GC, пам'ять, пул потоків
        .AddMeter(OrderMetrics.MeterName)   // власні метрики магазину
        .AddView("shop.order.value", new ExplicitBucketHistogramConfiguration
        {
            Boundaries = [500, 1000, 2000, 3000, 4000, 5000],
        })
        .AddPrometheusExporter());

var app = builder.Build();

app.UseOpenTelemetryPrometheusScrapingEndpoint(context =>
    context.Request.Path == "/metrics" && context.Connection.LocalPort == metricsPort);

app.MapPost("/orders", (Order order, OrderQueue queue, OrderMetrics metrics) =>
{
    metrics.Created(order);
    queue.Add(order);
    return Results.Accepted();
});

app.MapPut("/discount/{percent:int}", (int percent, OrderMetrics metrics) =>
{
    metrics.DiscountChanged(percent);
    return Results.NoContent();
});

app.Run();
