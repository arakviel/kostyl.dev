using System.Text.Json;

// Локальна імітація TurboSMS, AlphaSMS і Twilio. Дві останні цифри номера задають сценарій:
//   01 — відмова назавжди (неправильний номер)
//   02 — перша спроба отримує HTTP 503
//   03 — повідомлення прийнято, але не доставлено
//   04 — повідомлення прийнято, але відповідь загубилася (HTTP 502)

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
builder.Services.AddSingleton<Inbox>();
builder.Services.AddSingleton<Reports>();

var app = builder.Build();
var appUrl = app.Configuration["AppUrl"]!;

app.MapGet("/", (Inbox inbox) => Results.Content(inbox.Page(), "text/html; charset=utf-8"));
app.MapDelete("/", (Inbox inbox) => inbox.Clear());   // чистий стан між прогонами

// TurboSMS
app.MapPost("/turbosms/message/send.json", (JsonElement body, HttpRequest request, Inbox inbox, Reports reports) =>
{
    if (request.Headers.Authorization != "Bearer mock-token")
        return Turbo(105, "REQUIRED_AUTH", null);

    var phone = body.GetProperty("recipients")[0].GetString()!;
    var text = body.GetProperty("sms").GetProperty("text").GetString()!;
    var sequence = body.GetProperty("sequence_id").GetString()!;

    // Той самий sequence_id — повертаємо результат першого запиту, SMS не дублюється
    if (inbox.Find("turbosms", sequence) is { } known)
        return Turbo(507, "FAILED_DUPLICATE_REQUEST", new[] { Accepted(known) });

    var attempt = inbox.NextAttempt("turbosms", phone);
    if (phone.EndsWith("01"))
        return Turbo(802, "SUCCESS_MESSAGE_PARTIAL_ACCEPTED", new[]
        {
            new { phone, response_code = 305, message_id = (string?)null, response_status = "INVALID_PHONE" }
        });
    if (phone.EndsWith("02") && attempt == 1)
        return Results.StatusCode(503);

    var message = inbox.Add("turbosms", phone, text, sequence);
    reports.Schedule(message, delivered => Reports.TurboSms(appUrl, message, delivered));

    return phone.EndsWith("04")
        ? Results.StatusCode(502)
        : Turbo(0, "OK", new[] { Accepted(message) });

    static object Accepted(MockMessage m) =>
        new { phone = m.Phone, response_code = 0, message_id = (string?)m.Id, response_status = "OK" };

    static IResult Turbo(int code, string status, object? result) =>
        Results.Json(new { response_code = code, response_status = status, response_result = result });
});

// AlphaSMS
app.MapPost("/alphasms/api/json.php", (JsonElement body, Inbox inbox, Reports reports) =>
{
    if (body.GetProperty("auth").GetString() != "mock-key")
        return Results.Json(new { success = false, error = "Access denied" });

    var operation = body.GetProperty("data")[0];
    var id = operation.GetProperty("id").GetInt64();

    if (operation.GetProperty("type").GetString() == "status")
    {
        var found = inbox.Find("alphasms", id.ToString());
        return found is null
            ? Alpha(new { success = false, error = "Message not found" })
            : Alpha(new { success = true, data = new { id, msg_id = long.Parse(found.Id), status = "ACCEPTED" } });
    }

    var phone = operation.GetProperty("phone").GetInt64().ToString();
    var text = operation.GetProperty("sms_message").GetString()!;
    var hook = operation.GetProperty("hook").GetString()!;
    var attempt = inbox.NextAttempt("alphasms", phone);

    if (phone.EndsWith("01"))
        return Alpha(new { success = false, error = "Invalid phone number" });
    if (phone.EndsWith("02") && attempt == 1)
        return Results.StatusCode(503);

    var message = inbox.Add("alphasms", phone, text, id.ToString(), Random.Shared.Next(100_000_000, 999_999_999).ToString());
    reports.Schedule(message, delivered => Reports.AlphaSms(hook, id, message, delivered));

    return phone.EndsWith("04")
        ? Results.StatusCode(502)
        : Alpha(new { success = true, data = new { id, msg_id = long.Parse(message.Id), parts = 1 } });

    static IResult Alpha(object item) => Results.Json(new { success = true, data = new[] { item } });
});

// Twilio
app.MapPost("/2010-04-01/Accounts/{sid}/Messages.json",
    async (string sid, HttpRequest request, Inbox inbox, Reports reports) =>
{
    var form = await request.ReadFormAsync();
    var phone = form["To"].ToString();
    var text = form["Body"].ToString();
    var attempt = inbox.NextAttempt("twilio", phone);

    if (phone.EndsWith("01"))
        return Error(400, 21211, "The 'To' number is not a valid phone number.");
    if (phone.EndsWith("02") && attempt == 1)
        return Error(503, 20503, "Service unavailable");

    var message = inbox.Add("twilio", phone, text, Guid.NewGuid().ToString(), "SM" + Guid.NewGuid().ToString("N"));
    var callback = form["StatusCallback"].ToString();
    reports.Schedule(message, delivered => Reports.Twilio(callback, message, delivered), attempts: 1);

    // У Twilio немає ідентифікатора запиту: після загубленої відповіді повтор створить другу SMS
    return phone.EndsWith("04") && attempt == 1
        ? Error(502, 20500, "Bad gateway")
        : Results.Json(new { sid = message.Id, account_sid = sid, status = "queued", to = phone, body = text },
            statusCode: 201);

    static IResult Error(int status, int code, string text) =>
        Results.Json(new { status, code, message = text }, statusCode: status);
});

app.Run();
