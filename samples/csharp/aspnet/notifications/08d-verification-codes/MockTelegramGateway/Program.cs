using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    o.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});
builder.Services.AddHttpClient();
builder.Services.AddSingleton<World>();
builder.Services.AddSingleton<Callbacks>();

var app = builder.Build();

app.MapGet("/", (World world) => Results.Content(Pages.Chat(world), "text/html; charset=utf-8"));
app.MapDelete("/", (World world) => world.Clear());   // чистий стан між прогонами
app.MapGet("/codes/{phone}", (string phone, World world) => world.LastCode(phone));

// SMS-резерв: той самий контракт, що в SmsNotifier з лекції про SMS
app.MapPost("/sms", (SmsBody sms, World world) =>
{
    world.Sms.Enqueue(new Sms(sms.Phone, sms.Text, DateTime.Now));
    return Results.Accepted();
});

app.MapGateway();
app.Run();

public record SmsBody(string Phone, string Text);
