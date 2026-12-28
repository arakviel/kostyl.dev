using Microsoft.Extensions.Caching.Memory;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("shop"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        // Дописує в span ідентифікатор профілю: з траси можна перейти до flame graph.
        .AddProcessor(new Pyroscope.OpenTelemetry.PyroscopeSpanProcessor())
        .AddOtlpExporter());

builder.Services.AddMemoryCache(options => options.SizeLimit = 100);

var app = builder.Build();

// Fixed=true вмикає виправлений код: той самий трафік, інший профіль.
var isFixed = app.Configuration.GetValue<bool>("Fixed");
var catalog = Catalog.Create(products: 5_000, orders: 2_000);

app.MapGet("/report", () => isFixed ? Reports.Fast(catalog) : Reports.Slow(catalog));

// Кеш без обмежень: кожен новий запит пошуку лишається в пам'яті назавжди.
var pages = new ConcurrentDictionary<string, byte[]>();

app.MapGet("/search", (string q, IMemoryCache cache) =>
{
    var page = isFixed
        ? cache.GetOrCreate(q, entry =>
        {
            entry.Size = 1;
            return Pages.Render(q);
        })!
        : pages.GetOrAdd(q, Pages.Render);

    return Results.Bytes(page, "text/html");
});

app.Run();
