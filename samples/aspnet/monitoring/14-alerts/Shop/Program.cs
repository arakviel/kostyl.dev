using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddRuntimeInstrumentation()
        .AddPrometheusExporter());

var app = builder.Build();

app.UseOpenTelemetryPrometheusScrapingEndpoint(context =>
    context.Request.Path == "/metrics" && context.Connection.LocalPort == 9464);

// Несправності вмикаються на льоту, без перезапуску: так зручно викликати сповіщення.
var faults = new Faults(ErrorRate: 0, DelayMs: 0);
var leak = new List<byte[]>();

app.MapPost("/orders", async () =>
{
    var current = faults;
    await Task.Delay(current.DelayMs + Random.Shared.Next(10, 60));

    return Random.Shared.NextDouble() < current.ErrorRate
        ? Results.StatusCode(StatusCodes.Status500InternalServerError)
        : Results.Accepted();
});

app.MapPut("/faults", (Faults value) => faults = value);

// «Витік» пам'яті: масиви, на які хтось тримає посилання.
app.MapPost("/leak/{megabytes:int}", (int megabytes) =>
{
    var block = new byte[megabytes * 1024 * 1024];
    Array.Fill(block, (byte)1);   // без запису ОС не виділить сторінки фізично
    leak.Add(block);
    return Results.Ok(new { heldMegabytes = leak.Sum(b => b.Length) / 1024 / 1024 });
});

app.MapDelete("/leak", () =>
{
    leak.Clear();
    GC.Collect();
    return Results.NoContent();
});

app.Run();

public record Faults(double ErrorRate, int DelayMs);
