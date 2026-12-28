using Api;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

var database = builder.Configuration.GetConnectionString("Database")!;
var cache = builder.Configuration.GetConnectionString("Cache")!;
var instance = builder.Configuration["INSTANCE"] ?? Environment.MachineName;

builder.Services.AddSingleton(NpgsqlDataSource.Create(database));
var redis = ConfigurationOptions.Parse(cache);
// Немає з'єднання: команда одразу повертає помилку, а не чекає в черзі.
redis.BacklogPolicy = BacklogPolicy.FailFast;
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redis));
builder.Services.AddSingleton<Products>();

builder.Services.AddHealthChecks()
    // Без бази API не працює: Unhealthy.
    .AddNpgSql(database, name: "database", tags: ["ready"], timeout: TimeSpan.FromSeconds(2))
    // Без кешу API працює повільніше: Degraded.
    .AddRedis(
        services => services.GetRequiredService<IConnectionMultiplexer>(),
        name: "cache",
        failureStatus: HealthStatus.Degraded,
        tags: ["ready"],
        timeout: TimeSpan.FromSeconds(2))
    // Власна перевірка: копію можна вручну вивести з роботи.
    .AddCheck<DrainHealthCheck>("drain", tags: ["ready"]);

var app = builder.Build();

await app.Services.GetRequiredService<Products>().SeedAsync();

app.MapGet("/products", async (Products products) =>
{
    var (names, source) = await products.GetAsync();
    return new { instance, source, names };
});

// Liveness: процес відповідає. Жодних залежностей.
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false,
});

// Readiness: чи можна надсилати сюди трафік.
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
});

// Подробиці для людини.
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = (context, report) => context.Response.WriteAsJsonAsync(new
    {
        instance,
        status = report.Status.ToString(),
        checks = report.Entries.ToDictionary(
            entry => entry.Key,
            entry => entry.Value.Status.ToString()),
    }),
});

app.Run();
