// Найпростіший отримувач webhook: друкує, що саме надіслала Grafana.
// У житті на цьому місці стоїть система чергувань або бот.
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddSimpleConsole(options => options.SingleLine = true);
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);

var app = builder.Build();

app.MapPost("/alerts", (JsonElement body, ILogger<Program> logger) =>
{
    foreach (var alert in body.GetProperty("alerts").EnumerateArray())
    {
        var labels = alert.GetProperty("labels");
        var annotations = alert.GetProperty("annotations");

        logger.LogInformation("{Status}: {Alert} ({Severity}). {Summary}",
            alert.GetProperty("status").GetString(),
            labels.GetProperty("alertname").GetString(),
            labels.TryGetProperty("severity", out var severity) ? severity.GetString() : "-",
            annotations.TryGetProperty("summary", out var summary) ? summary.GetString() : "");
    }

    return Results.Ok();
});

app.Run();
