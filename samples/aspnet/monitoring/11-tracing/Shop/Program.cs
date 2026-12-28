using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;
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

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("shop", serviceVersion: "1.0.0"))
    .WithTracing(tracing =>
    {
        tracing
            .AddSource(Telemetry.SourceName)        // власні spans
            .AddAspNetCoreInstrumentation()         // вхідні запити
            .AddHttpClientInstrumentation()         // вихідні запити
            .AddNpgsql()                            // SQL
            .AddOtlpExporter();                     // адреса з OTEL_EXPORTER_OTLP_ENDPOINT

        // Для навчання: ті самі spans текстом у консолі.
        if (builder.Configuration.GetValue("Tracing:Console", false))
        {
            tracing.AddConsoleExporter();
        }
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<ShopDbContext>().Database.EnsureCreatedAsync();
}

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

    var paid = await payment.ChargeAsync(order.Id, order.Total, request.CardNumber);
    order.Status = paid ? "paid" : "declined";
    await db.SaveChangesAsync();

    Activity.Current?.AddEvent(new ActivityEvent(paid ? "order paid" : "payment declined"));
    logger.LogInformation("Order {OrderId} is {Status}", order.Id, order.Status);

    return paid
        ? Results.Created($"/orders/{order.Id}", new { order.Id })
        : Results.StatusCode(StatusCodes.Status402PaymentRequired);
});

app.Run();
