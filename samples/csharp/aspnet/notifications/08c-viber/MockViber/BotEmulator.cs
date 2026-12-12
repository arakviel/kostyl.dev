using System.Text.Json;

// Методи Bot API та дії "користувача Viber"
public static class BotEmulator
{
    public static void MapBot(this WebApplication app)
    {
        app.MapPost("/pa/set_webhook", async (JsonElement body, HttpRequest request, World world, Callbacks callbacks) =>
        {
            if (request.Headers["X-Viber-Auth-Token"] != Secrets.ViberToken)
                return Answer(2, "invalidAuthToken");

            var url = body.GetProperty("url").GetString()!;
            world.WebhookUrl = null;
            if (url.Length == 0)
                return Answer(0, "ok");   // порожня адреса вимикає webhook

            // Viber одразу перевіряє адресу подією webhook і чекає HTTP 200
            var ok = await callbacks.ViberAsync(url, new { @event = "webhook", timestamp = Now(), message_token = world.NextToken() });
            if (!ok)
                return Answer(1, "invalidUrl");

            world.WebhookUrl = url;
            return Answer(0, "ok");
        });

        app.MapPost("/pa/send_message", (JsonElement body, HttpRequest request, World world, Callbacks callbacks) =>
        {
            if (request.Headers["X-Viber-Auth-Token"] != Secrets.ViberToken)
                return Answer(2, "invalidAuthToken");
            if (body.GetProperty("receiver").GetString() != World.UserId)
                return Answer(5, "receiverNotRegistered");
            if (!world.Subscribed && !world.WelcomeAllowed)
                return Answer(6, "receiverNotSubscribed");

            world.WelcomeAllowed = false;
            string? buttonText = null, buttonUrl = null;
            if (body.TryGetProperty("keyboard", out var keyboard))
            {
                var button = keyboard.GetProperty("Buttons")[0];
                buttonText = button.GetProperty("Text").GetString();
                buttonUrl = button.GetProperty("ActionBody").GetString();
            }

            var entry = new ChatEntry(true, body.GetProperty("text").GetString()!, buttonText, buttonUrl);
            world.Chat.Enqueue(entry);
            var token = world.NextToken();
            _ = ReceiptsAsync(world, callbacks, entry, token);

            return Results.Json(new { status = 0, status_message = "ok", message_token = token, billing_status = 1 });
        });

        // Далі — не Viber API, а кнопки сторінки: що робить користувач у телефоні
        app.MapPost("/user/open", async (HttpRequest request, World world, Callbacks callbacks) =>
        {
            var context = (await request.ReadFormAsync())["context"].ToString();
            world.WelcomeAllowed = !world.Subscribed;
            await EventAsync(world, callbacks, new
            {
                @event = "conversation_started", timestamp = Now(), message_token = world.NextToken(),
                type = "open", context = context.Length == 0 ? null : context,
                user = User(), subscribed = world.Subscribed
            });
            return Results.Redirect("/");
        });

        app.MapPost("/user/message", async (HttpRequest request, World world, Callbacks callbacks) =>
        {
            var text = (await request.ReadFormAsync())["text"].ToString();
            world.Chat.Enqueue(new ChatEntry(false, text, null, null));
            world.Subscribed = true;   // перше повідомлення боту підписує користувача
            await EventAsync(world, callbacks, new
            {
                @event = "message", timestamp = Now(), message_token = world.NextToken(),
                sender = User(), message = new { type = "text", text }
            });
            return Results.Redirect("/");
        });

        app.MapPost("/user/unsubscribe", async (World world, Callbacks callbacks) =>
        {
            world.Subscribed = false;
            await EventAsync(world, callbacks, new
            {
                @event = "unsubscribed", timestamp = Now(), message_token = world.NextToken(), user_id = World.UserId
            });
            return Results.Redirect("/");
        });
    }

    private static async Task ReceiptsAsync(World world, Callbacks callbacks, ChatEntry entry, long token)
    {
        foreach (var (name, note) in new[] { ("delivered", "доставлено"), ("seen", "прочитано") })
        {
            await Task.Delay(TimeSpan.FromSeconds(1.5));
            entry.Note = note;
            await EventAsync(world, callbacks, new
            {
                @event = name, timestamp = Now(), message_token = token, user_id = World.UserId
            });
        }
    }

    private static Task EventAsync(World world, Callbacks callbacks, object payload) =>
        world.WebhookUrl is { } url ? callbacks.ViberAsync(url, payload) : Task.CompletedTask;

    private static object User() => new { id = World.UserId, name = World.UserName, country = "UA", language = "uk" };

    private static long Now() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    private static IResult Answer(int status, string message) =>
        Results.Json(new { status, status_message = message });
}
