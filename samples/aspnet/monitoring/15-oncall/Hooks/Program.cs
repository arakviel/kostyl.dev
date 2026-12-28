// «Телефони» команди: замість SMS GoAlert надсилає кожному webhook, а тут видно, кого і коли потривожили.
using System.Collections.Concurrent;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddSimpleConsole(options =>
{
    options.SingleLine = true;
    options.TimestampFormat = "HH:mm:ss ";
});
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);

var app = builder.Build();

// Коди підтвердження, які GoAlert надсилає на новий спосіб сповіщення.
var codes = new ConcurrentDictionary<string, string>();

app.MapPost("/page/{person}", (string person, JsonElement body, ILogger<Program> logger) =>
{
    if (Read(body, "Type") == "Verification")
    {
        codes[person] = Read(body, "Code");
    }

    logger.LogInformation("{Person} отримує {Type}: #{Alert} {Text}",
        person,
        Read(body, "Type"),
        Read(body, "AlertID"),
        Read(body, "Summary") + Read(body, "LogEntry"));

    return Results.Ok();
});

app.MapGet("/code/{person}", (string person) =>
    codes.TryGetValue(person, out var code) ? Results.Text(code) : Results.NotFound());

app.Run();

static string Read(JsonElement body, string name) =>
    body.TryGetProperty(name, out var value) ? value.ToString() : "";
