using Shop;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<OrderQueue>();
builder.Services.AddSingleton<OrderMetrics>();
builder.Services.AddHostedService<OrderWorker>();

var app = builder.Build();

// Демонстрація помилки з кардинальністю: dotnet run -- --TagUser=true
var tagUser = app.Configuration.GetValue<bool>("TagUser");

app.MapPost("/orders", (Order order, OrderQueue queue, OrderMetrics metrics) =>
{
    metrics.Created(order, tagUser);
    queue.Add(order);
    return Results.Accepted();
});

app.MapPut("/discount/{percent:int}", (int percent, OrderMetrics metrics) =>
{
    metrics.DiscountChanged(percent);
    return Results.NoContent();
});

app.Run();
