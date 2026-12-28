using System.Diagnostics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(logger => logger
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .WriteTo.Console(new RenderedCompactJsonFormatter()));

var source = new ActivitySource("Payment.Bank");

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("payment", serviceVersion: "1.0.0"))
    .WithTracing(tracing =>
    {
        tracing
            .AddSource(source.Name)
            .AddAspNetCoreInstrumentation()
            .AddOtlpExporter();

        if (builder.Configuration.GetValue("Tracing:Console", false))
        {
            tracing.AddConsoleExporter();
        }
    });

var app = builder.Build();

app.MapPost("/charge", async (ChargeRequest request, HttpRequest http, ILogger<Program> logger) =>
{
    // Заголовок прийшов від магазину: з нього ASP.NET Core взяв TraceId цього запиту.
    logger.LogInformation("Charging order {OrderId}, traceparent {Traceparent}",
        request.OrderId, http.Headers.TraceParent.ToString());

    using var span = source.StartActivity("call bank");
    // decimal потрапив би в трасу рядком, і порівняння "> 4000" у TraceQL не спрацювало б.
    span?.SetTag("payment.amount", (double)request.Amount);

    try
    {
        await CallBankAsync(request.CardNumber);
    }
    catch (TimeoutException exception)
    {
        span?.SetStatus(ActivityStatusCode.Error, exception.Message);
        span?.AddException(exception);
        return Results.StatusCode(StatusCodes.Status504GatewayTimeout);
    }

    var declined = request.CardNumber.EndsWith("0000", StringComparison.Ordinal);
    span?.SetTag("payment.declined", declined);

    return declined ? Results.StatusCode(StatusCodes.Status402PaymentRequired) : Results.Ok();
});

app.Run();

// Імітація банку: кожна десята відповідь повільна, картка на 9999 не відповідає зовсім.
static async Task CallBankAsync(string cardNumber)
{
    if (cardNumber.EndsWith("9999", StringComparison.Ordinal))
    {
        await Task.Delay(1500);
        throw new TimeoutException("Bank did not respond in 1500 ms");
    }

    await Task.Delay(Random.Shared.NextDouble() < 0.1 ? Random.Shared.Next(600, 900) : Random.Shared.Next(20, 60));
}

public record ChargeRequest(int OrderId, decimal Amount, string CardNumber);
