#:sdk Microsoft.NET.Sdk.Web

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddScoped<Repository>();
builder.Services.AddHostedService<Worker>();
builder.Build().Run();

public class Repository
{
    public Guid Id { get; } = Guid.NewGuid();
}

public class Worker(IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var ids = new HashSet<Guid>();

        for (var i = 1; i <= 3; i++)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<Repository>();
            ids.Add(repository.Id);
            Console.WriteLine($"Ітерація {i}");
        }

        Console.WriteLine($"Різних екземплярів: {ids.Count}");
    }
}
