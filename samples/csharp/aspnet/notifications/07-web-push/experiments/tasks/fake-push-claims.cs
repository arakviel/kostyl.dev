#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

using System.Buffers.Text;
using System.Text.Json;

// Замінник push service: показує, що саме надсилає наш сервер, і відповідає заданим кодом
var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();

app.MapPost("/send/{status:int}", async (int status, HttpRequest request) =>
{
    using var body = new MemoryStream();
    await request.Body.CopyToAsync(body);

    Console.WriteLine($"POST /send/{status}");
    foreach (var name in new[] { "TTL", "Urgency", "Content-Encoding", "Authorization" })
        Console.WriteLine($"  {name}: {Shorten(request.Headers[name].ToString())}");
    Console.WriteLine($"  тіло: {body.Length} байтів, перші 16: {Convert.ToHexString(body.ToArray(), 0, 16)}");

    // Authorization: vapid t=<JWT>, k=<публічний ключ>
    var jwt = request.Headers.Authorization.ToString().Split("t=")[1].Split(',')[0];
    var claims = JsonDocument.Parse(Base64Url.DecodeFromChars(jwt.Split('.')[1])).RootElement;
    var left = DateTimeOffset.FromUnixTimeSeconds(claims.GetProperty("exp").GetInt64()) - DateTimeOffset.UtcNow;

    Console.WriteLine($"  aud: {claims.GetProperty("aud")}");
    Console.WriteLine($"  sub: {claims.GetProperty("sub")}");
    Console.WriteLine($"  токен дійсний ще {left.TotalHours:F0} год");

    return Results.StatusCode(status);
});

app.Run("http://localhost:5121");

static string Shorten(string value) =>
    value.Length > 60 ? value[..60] + "..." : value.Length == 0 ? "(немає)" : value;
