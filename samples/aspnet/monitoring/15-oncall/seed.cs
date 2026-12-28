// Наповнює GoAlert: троє людей, тижнева ротація, політика ескалації, сервіс і ключ для Grafana.
// Запускається зі setup.sh. Те саме можна натиснути в інтерфейсі.
#:property PublishAot=false

using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

// Назви латиницею: GoAlert вимагає, щоб вони починалися з латинської літери.
const string Url = "http://localhost:8081";

var handler = new HttpClientHandler { CookieContainer = new CookieContainer(), AllowAutoRedirect = false };
using var http = new HttpClient(handler) { BaseAddress = new Uri(Url) };
http.DefaultRequestHeaders.Referrer = new Uri(Url + "/");
using var hooks = new HttpClient { BaseAddress = new Uri("http://localhost:5119") };

var login = await http.PostAsync("/api/v2/identity/providers/basic", new FormUrlEncodedContent(
    new Dictionary<string, string> { ["username"] = "admin", ["password"] = "oncall-demo-pass" }));
if (login.StatusCode != HttpStatusCode.Found)
{
    throw new InvalidOperationException($"Вхід не вдався: {login.StatusCode}");
}

// Webhook як спосіб сповіщення вимкнений за замовчуванням.
await Graph("setConfig(input: $input)", "[ConfigValueInput!]",
    new JsonArray(new JsonObject { ["id"] = "Webhook.Enable", ["value"] = "true" }));

var olena = await Person("olena", "Olena");
var taras = await Person("taras", "Taras");
var iryna = await Person("iryna", "Iryna (team lead)");

var everyDay = new JsonArray(Enumerable.Repeat(true, 7).Select(day => (JsonNode)day).ToArray());

var schedule = await Create("createSchedule", "CreateScheduleInput!", new JsonObject
{
    ["name"] = "Shop on-call",
    ["timeZone"] = "Europe/Kyiv",
    ["targets"] = new JsonArray(new JsonObject
    {
        // Олена й Тарас чергують по тижню по черзі.
        ["newRotation"] = new JsonObject
        {
            ["name"] = "Weekly rotation",
            ["timeZone"] = "Europe/Kyiv",
            ["type"] = "weekly",
            ["start"] = DateTimeOffset.UtcNow.Date.ToString("yyyy-MM-ddT00:00:00Z"),
            ["userIDs"] = new JsonArray(olena, taras),
        },
        ["rules"] = new JsonArray(new JsonObject
        {
            ["start"] = "00:00",
            ["end"] = "00:00",
            ["weekdayFilter"] = everyDay,
        }),
    }),
});

var policy = await Create("createEscalationPolicy", "CreateEscalationPolicyInput!", new JsonObject
{
    ["name"] = "Shop escalation",
    ["repeat"] = 1,
    ["steps"] = new JsonArray(
        // Черговий має хвилину, щоб підтвердити. У житті 5–15 хвилин.
        new JsonObject { ["delayMinutes"] = 1, ["targets"] = Targets("schedule", schedule) },
        new JsonObject { ["delayMinutes"] = 5, ["targets"] = Targets("user", iryna) }),
});

var service = await Create("createService", "CreateServiceInput!", new JsonObject
{
    ["name"] = "Shop",
    ["description"] = "Shop API",
    ["escalationPolicyID"] = policy,
});

var key = await Create("createIntegrationKey", "CreateIntegrationKeyInput!", new JsonObject
{
    ["serviceID"] = service,
    ["type"] = "grafana",
    ["name"] = "Grafana",
});

File.WriteAllText(".env", $"GOALERT_WEBHOOK_URL=http://goalert:8081/api/v2/grafana/incoming?token={key}\n");
Console.WriteLine("Готово: GoAlert налаштований, адресу інтеграції записано в .env");

async Task<string> Person(string username, string name)
{
    var id = await Create("createUser", "CreateUserInput!", new JsonObject
    {
        ["username"] = username,
        ["password"] = "oncall-demo-pass",
        ["name"] = name,
        ["email"] = $"{username}@shop.example",
        ["role"] = "user",
    });

    var contact = await Create("createUserContactMethod", "CreateUserContactMethodInput!", new JsonObject
    {
        ["userID"] = id,
        ["name"] = "Phone",
        ["dest"] = new JsonObject
        {
            ["type"] = "builtin-webhook",
            ["args"] = new JsonObject { ["webhook_url"] = $"http://hooks:8080/page/{username}" },
        },
        // Сповіщати одразу, щойно настала черга.
        ["newUserNotificationRule"] = new JsonObject { ["delayMinutes"] = 0 },
    });

    await Verify(username, contact);

    return id;
}

// Доки спосіб сповіщення не підтверджений кодом, GoAlert ним не користується.
async Task Verify(string username, string contact)
{
    await Graph("sendContactMethodVerification(input: $input)", "SendContactMethodVerificationInput!",
        new JsonObject { ["contactMethodID"] = contact });

    for (var attempt = 0; attempt < 30; attempt++)
    {
        await Task.Delay(1000);
        var response = await hooks.GetAsync($"/code/{username}");
        if (!response.IsSuccessStatusCode)
        {
            continue;
        }

        var code = int.Parse(await response.Content.ReadAsStringAsync());
        await Graph("verifyContactMethod(input: $input)", "VerifyContactMethodInput!",
            new JsonObject { ["contactMethodID"] = contact, ["code"] = code });
        return;
    }

    throw new TimeoutException($"Код підтвердження для {username} не надійшов");
}

JsonArray Targets(string type, string id) => new(new JsonObject { ["type"] = type, ["id"] = id });

async Task<string> Create(string mutation, string inputType, JsonNode input) =>
    (await Graph($"{mutation}(input: $input) {{ id }}", inputType, input))[mutation]!["id"]!.GetValue<string>();

async Task<JsonNode> Graph(string field, string inputType, JsonNode input)
{
    var response = await http.PostAsJsonAsync("/api/graphql", new JsonObject
    {
        ["query"] = $"mutation($input: {inputType}) {{ {field} }}",
        ["variables"] = new JsonObject { ["input"] = input },
    });
    var body = (await response.Content.ReadFromJsonAsync<JsonNode>())!;

    return body["errors"] is { } errors
        ? throw new InvalidOperationException(errors.ToJsonString())
        : body["data"]!;
}
