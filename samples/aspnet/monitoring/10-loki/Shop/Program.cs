using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Serilog.Sinks.Grafana.Loki;
using Shop;

// Тимчасовий логер: помилки запуску мають потрапити в лог ще до читання конфігурації.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddSerilog((services, logger) =>
    {
        logger
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            // Пошта й номер картки не мають потрапити в лог, навіть коли об'єкт пишуть цілком.
            .Destructure.ByTransforming<Customer>(c => new
            {
                c.Id,
                Card = "****" + c.CardNumber[^Math.Min(4, c.CardNumber.Length)..],
            });

        // Пряма відправка в Loki без агента: вмикається, коли задано Loki:Url.
        if (builder.Configuration["Loki:Url"] is { Length: > 0 } lokiUrl)
        {
            logger.WriteTo.GrafanaLoki(
                lokiUrl,
                [new LokiLabel { Key = "service_name", Value = "api-direct" }],
                textFormatter: new RenderedCompactJsonFormatter());
        }
    });

    var app = builder.Build();

    app.UseMiddleware<CorrelationIdMiddleware>();

    // Один запис на запит замість кількох службових.
    app.UseSerilogRequestLogging(options =>
    {
        options.GetLevel = (context, _, exception) =>
            exception is not null || context.Response.StatusCode >= 500 ? LogEventLevel.Error
            : context.Request.Path.StartsWithSegments("/health") ? LogEventLevel.Debug
            : LogEventLevel.Information;
        options.EnrichDiagnosticContext = (diagnostics, context) =>
            diagnostics.Set("UserAgent", context.Request.Headers.UserAgent.ToString());
    });

    app.MapGet("/health", () => Results.Ok());

    var lastOrderId = 1000;

    app.MapPost("/orders", (Order order, ILogger<Program> logger) =>
    {
        var orderId = Interlocked.Increment(ref lastOrderId);

        logger.LogDebug("Received order {@Order}", order);

        if (order.Total <= 0)
        {
            logger.LogWarning("Order rejected: total {Total} is not positive", order.Total);
            return Results.BadRequest();
        }

        if (order.Total > 5000)
        {
            logger.LogWarning("Order {OrderId} needs manual review: total {Total}", orderId, order.Total);
        }

        try
        {
            Charge(order);
        }
        catch (InvalidOperationException exception)
        {
            logger.LogError(exception, "Payment failed for order {OrderId}", orderId);
            return Results.StatusCode(StatusCodes.Status502BadGateway);
        }

        logger.LogInformation(
            "Order {OrderId} created for customer {CustomerId}, total {Total}",
            orderId, order.Customer.Id, order.Total);

        return Results.Created($"/orders/{orderId}", new { orderId });
    });

    // Той самий факт двома способами: інтерполяція та шаблон повідомлення.
    app.MapGet("/compare/{orderId:int}", (int orderId, ILogger<Program> logger) =>
    {
#pragma warning disable CA2254
        logger.LogInformation($"Order {orderId} viewed");
#pragma warning restore CA2254
        logger.LogInformation("Order {OrderId} viewed", orderId);
        return Results.Ok();
    });

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Application terminated unexpectedly");
}
finally
{
    // Без цього останні записи можуть лишитися в буфері.
    Log.CloseAndFlush();
}

// Імітація платіжного сервісу: картки, що закінчуються на 0000, відхиляються.
static void Charge(Order order)
{
    if (order.Customer.CardNumber.EndsWith("0000", StringComparison.Ordinal))
    {
        throw new InvalidOperationException("Payment provider declined the card");
    }
}
