using Npgsql;
using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("Npgsql", LogLevel.Warning);

// Розмір пулу з'єднань задається в рядку підключення: це «вузьке місце» демо.
builder.Services.AddNpgsqlDataSource(
    builder.Configuration.GetConnectionString("Shop")!,
    dataSource => dataSource.Name = "shop");

builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter("Npgsql")
        .AddPrometheusExporter());

var app = builder.Build();

app.UseOpenTelemetryPrometheusScrapingEndpoint(context =>
    context.Request.Path == "/metrics" && context.Connection.LocalPort == 9464);

app.MapGet("/products", async (NpgsqlDataSource db) =>
{
    await using var command = db.CreateCommand("SELECT id, name, price FROM products ORDER BY id LIMIT 20");
    await using var reader = await command.ExecuteReaderAsync();

    var products = new List<Product>();
    while (await reader.ReadAsync())
    {
        products.Add(new Product(reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2)));
    }

    return products;
});

app.MapPost("/orders", async (Order order, NpgsqlDataSource db, ILogger<Program> logger) =>
{
    try
    {
        // pg_sleep імітує «важкий» запит: з'єднання зайняте щонайменше 20 мс.
        await using var command = db.CreateCommand(
            "INSERT INTO orders (product_id, quantity) SELECT $1, $2 FROM pg_sleep(0.02)");
        command.Parameters.Add(new() { Value = order.ProductId });
        command.Parameters.Add(new() { Value = order.Quantity });
        await command.ExecuteNonQueryAsync();

        return Results.Accepted();
    }
    catch (NpgsqlException exception)
    {
        // Вільного з'єднання не дочекалися за Timeout секунд.
        logger.LogWarning("Замовлення відхилено: {Reason}", exception.Message);
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }
});

app.Run();

public record Product(int Id, string Name, decimal Price);

public record Order(int ProductId, int Quantity);
