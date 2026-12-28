using Npgsql;
using Shop;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Shop")!;
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddSingleton<LoyaltyService>();
builder.AddShopTelemetry();

var app = builder.Build();

await Database.SeedAsync(app.Services.GetRequiredService<NpgsqlDataSource>());

app.MapGet("/products", () => Catalog.Products);

app.MapPost("/checkout", async (
    Order order,
    LoyaltyService loyalty,
    ILogger<Program> logger,
    CancellationToken requestAborted) =>
{
    var product = Catalog.Find(order.ProductId);
    if (product is null)
    {
        return Results.NotFound();
    }

    // На розрахунок знижки відводиться одна секунда.
    using var deadline = CancellationTokenSource.CreateLinkedTokenSource(requestAborted);
    deadline.CancelAfter(TimeSpan.FromSeconds(1));

    try
    {
        var discount = await loyalty.GetDiscountAsync(order.CustomerId, deadline.Token);
        logger.LogInformation("Checkout processed");
        return Results.Ok(new { total = product.Price * (1 - discount) });
    }
    catch (OperationCanceledException exception) when (!requestAborted.IsCancellationRequested)
    {
        logger.LogError(exception, "Checkout failed for customer {CustomerId}", order.CustomerId);
        return Results.Problem("Не вдалося розрахувати знижку");
    }
});

app.Run();

internal sealed record Order(int CustomerId, int ProductId);
