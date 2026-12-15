// Справжній застосунок на Kestrel і справжній HTTP-запит: порядок кроків — порядок виконання middleware.
namespace WebViz;

public static class Pipeline
{
    /// <summary>Стан шарів конвеєра та крок запису.</summary>
    private sealed class Flow(Recorder recorder, params (string Id, string Title)[] layers)
    {
        private readonly List<LayerView> _layers = [.. layers.Select(l => new LayerView(l.Id, l.Title, "idle"))];
        private string _request = "";
        private int? _status;

        public void Begin(string request)
        {
            _request = request;
            _status = null;

            for (int i = 0; i < _layers.Count; i++)
            {
                _layers[i] = _layers[i] with { State = "idle" };
            }
        }

        public void Set(string layer, string state)
        {
            int i = _layers.FindIndex(l => l.Id == layer);
            _layers[i] = _layers[i] with { State = state };
        }

        public void Status(int status) => _status = status;

        /// <summary>Шари, до яких запит так і не дійшов.</summary>
        public void Skip()
        {
            for (int i = 0; i < _layers.Count; i++)
            {
                if (_layers[i].State == "idle")
                {
                    _layers[i] = _layers[i] with { State = "skipped" };
                }
            }
        }

        public void Step(string at, string note, string? layer = null, string? direction = null, int nth = 1) =>
            recorder.Add(at, note, pipeline: new PipelineView(_request, [.. _layers], layer, direction, _status), nth: nth);
    }

    private static WebApplication Create()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production" });
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        return builder.Build();
    }

    private static async Task Send(WebApplication app, int expected, params (string Name, string Value)[] headers)
    {
        using var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()), Timeout = TimeSpan.FromSeconds(10) };
        using var request = new HttpRequestMessage(HttpMethod.Get, "/");

        foreach (var (name, value) in headers)
        {
            request.Headers.Add(name, value);
        }

        using HttpResponseMessage response = await client.SendAsync(request);

        if ((int)response.StatusCode != expected)
        {
            throw new InvalidOperationException($"запит повернув {(int)response.StatusCode}, очікувано {expected}");
        }
    }

    // ---- Use і next -----------------------------------------------------------------

    private const string BackCode = """
        app.Use(async (context, next) =>
        {
            Console.WriteLine($"[1] Вхідний запит: {context.Request.Path}");
            await next();
            Console.WriteLine($"[4] Відповідь сформовано. Статус: {context.Response.StatusCode}");
        });

        app.Use(async (context, next) =>
        {
            Console.WriteLine("[2] Я другий middleware.");
            await next();
            Console.WriteLine("[3] Завершую другий middleware.");
        });

        app.MapGet("/", () => "Hello!");
        """;

    public static async Task<Scene> ThereAndBack()
    {
        var r = new Recorder("back", "Туди й назад", "pipeline", BackCode);
        var flow = new Flow(r, ("first", "middleware 1"), ("second", "middleware 2"), ("endpoint", "endpoint GET /"));
        await using WebApplication app = Create();

        app.Use(async (context, next) =>
        {
            flow.Set("first", "run");
            r.Out.Add($"[1] Вхідний запит: {context.Request.Path}");
            flow.Step("[1]", "Запит спершу потрапляє в перший зареєстрований middleware.", "first", "in");
            flow.Set("first", "wait");
            flow.Step("await next();", "next() передає запит далі. Перший middleware чекає, поки все нижче закінчиться.", "second", "in");
            await next();
            flow.Set("first", "run");
            r.Out.Add($"[4] Відповідь сформовано. Статус: {context.Response.StatusCode}");
            flow.Status(context.Response.StatusCode);
            flow.Step("[4]", "Виконання повернулося сюди: видно вже готовий статус.", "first", "out");
            flow.Set("first", "done");
        });

        app.Use(async (context, next) =>
        {
            flow.Set("second", "run");
            r.Out.Add("[2] Я другий middleware.");
            flow.Step("[2]", "Другий middleware виконує свою частину «до».", "second", "in");
            flow.Set("second", "wait");
            flow.Step("await next();", "Знову next(): запит іде до endpoint.", "endpoint", "in", nth: 2);
            await next();
            flow.Set("second", "run");
            r.Out.Add("[3] Завершую другий middleware.");
            flow.Step("[3]", "Відповідь повертається у зворотному порядку: спочатку другий middleware.", "second", "out");
            flow.Set("second", "done");
        });

        app.MapGet("/", () =>
        {
            flow.Set("endpoint", "run");
            flow.Step("app.MapGet", "Endpoint виконався й повернув тіло відповіді.", "endpoint", "out");
            flow.Set("endpoint", "done");
            return "Hello!";
        });

        await app.StartAsync();
        flow.Begin("GET /");
        flow.Step("app.Use", "Приходить запит GET /. Конвеєр складений із того, що зареєстровано, у тому ж порядку.");
        await Send(app, 200);
        flow.Step("app.MapGet", "Клієнт отримує 200. Кожен middleware побачив запит двічі: дорогою туди й назад.");
        await app.StopAsync();

        return r.Check("[1] Вхідний запит: /", "[2] Я другий middleware.", "[3] Завершую другий middleware.", "[4] Відповідь сформовано. Статус: 200");
    }

    // ---- коротке замикання --------------------------------------------------------------

    private const string ShortCode = """
        app.Use(async (context, next) =>
        {
            Console.WriteLine("журнал: прийшов запит");
            await next();
            Console.WriteLine($"журнал: статус {context.Response.StatusCode}");
        });

        app.Use(async (context, next) =>
        {
            if (!context.Request.Headers.ContainsKey("X-Key"))
            {
                context.Response.StatusCode = 401;
                return;                              // next не викликано
            }

            await next();
        });

        app.MapGet("/", () => "Hello!");
        """;

    public static async Task<Scene> ShortCircuit()
    {
        var r = new Recorder("short", "Коротке замикання", "pipeline", ShortCode);
        var flow = new Flow(r, ("log", "журнал"), ("key", "перевірка ключа"), ("endpoint", "endpoint GET /"));
        await using WebApplication app = Create();

        app.Use(async (context, next) =>
        {
            flow.Set("log", "run");
            r.Out.Add("журнал: прийшов запит");
            flow.Step("журнал: прийшов", "Журнал стоїть першим, тож бачить кожен запит.", "log", "in");
            flow.Set("log", "wait");
            await next();
            flow.Set("log", "run");
            flow.Status(context.Response.StatusCode);
            r.Out.Add($"журнал: статус {context.Response.StatusCode}");
            flow.Step("журнал: статус", context.Response.StatusCode == 401
                ? "Частина «після next» першого middleware виконується й для відхиленого запиту."
                : "Відповідь готова, журнал бачить 200.", "log", "out");
            flow.Set("log", "done");
        });

        app.Use(async (context, next) =>
        {
            flow.Set("key", "run");

            if (!context.Request.Headers.ContainsKey("X-Key"))
            {
                flow.Step("ContainsKey", "Заголовка X-Key немає.", "key", "in");
                context.Response.StatusCode = 401;
                flow.Status(401);
                flow.Set("key", "done");
                flow.Skip();
                flow.Step("return;", "Middleware виставляє 401 і не викликає next(): до endpoint запит не дійде.", "key", "out");
                return;
            }

            flow.Step("ContainsKey", "Заголовок X-Key є.", "key", "in");
            flow.Set("key", "wait");
            flow.Step("await next();", "Передаємо запит далі.", "endpoint", "in", nth: 2);
            await next();
            flow.Set("key", "done");
        });

        app.MapGet("/", () =>
        {
            flow.Set("endpoint", "run");
            flow.Step("app.MapGet", "Цей запит дійшов до endpoint.", "endpoint", "out");
            flow.Set("endpoint", "done");
            return "Hello!";
        });

        await app.StartAsync();
        flow.Begin("GET /  (без X-Key)");
        flow.Step("app.Use", "Перший запит: без заголовка X-Key.");
        await Send(app, 401);
        flow.Begin("GET /  (X-Key: 1)");
        flow.Step("app.Use", "Другий запит: із заголовком.");
        await Send(app, 200, ("X-Key", "1"));
        await app.StopAsync();

        return r.Check("журнал: прийшов запит", "журнал: статус 401", "журнал: прийшов запит", "журнал: статус 200");
    }

    // ---- виняток ---------------------------------------------------------------------

    private const string ErrorCode = """
        app.Use(async (context, next) =>
        {
            try
            {
                await next();
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine($"перехоплено: {error.Message}");
                context.Response.StatusCode = 500;
            }
        });

        app.Use(async (context, next) =>
        {
            Console.WriteLine("до next");
            await next();
            Console.WriteLine("після next");         // не виконається
        });

        app.MapGet("/", string () => throw new InvalidOperationException("збій у endpoint"));
        """;

    public static async Task<Scene> Errors()
    {
        var r = new Recorder("errors", "Виняток", "pipeline", ErrorCode);
        var flow = new Flow(r, ("catch", "обробник помилок"), ("middle", "middleware 2"), ("endpoint", "endpoint GET /"));
        await using WebApplication app = Create();

        app.Use(async (context, next) =>
        {
            try
            {
                flow.Set("catch", "wait");
                flow.Step("await next();", "Обробник помилок нічого не робить «до», а лише обгортає next() у try.", "catch", "in");
                await next();
            }
            catch (InvalidOperationException error)
            {
                flow.Set("middle", "failed");
                flow.Set("catch", "run");
                r.Out.Add($"перехоплено: {error.Message}");
                flow.Step("перехоплено", "Виняток пройшов крізь усі шари нижче й спійманий тут.", "catch", "out");
                context.Response.StatusCode = 500;
                flow.Status(500);
                flow.Set("catch", "done");
                flow.Step("StatusCode = 500", "Замість обірваного з'єднання клієнт отримає 500.", "catch", "out");
            }
        });

        app.Use(async (context, next) =>
        {
            flow.Set("middle", "run");
            r.Out.Add("до next");
            flow.Step("\"до next\"", "Другий middleware виконує частину «до».", "middle", "in");
            flow.Set("middle", "wait");
            flow.Step("await next();", "І передає запит далі.", "endpoint", "in", nth: 2);
            await next();
            r.Out.Add("після next");
        });

        app.MapGet("/", string () =>
        {
            flow.Set("endpoint", "run");
            flow.Step("app.MapGet", "Endpoint кидає виняток.", "endpoint", "out");
            flow.Set("endpoint", "failed");
            throw new InvalidOperationException("збій у endpoint");
        });

        await app.StartAsync();
        flow.Begin("GET /");
        flow.Step("app.Use", "Обробник помилок зареєстрований першим, тому охоплює все, що нижче.");
        await Send(app, 500);
        await app.StopAsync();

        return r.Check("до next", "перехоплено: збій у endpoint");
    }
}
