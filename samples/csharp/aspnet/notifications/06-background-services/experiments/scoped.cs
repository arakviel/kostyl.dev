#:sdk Microsoft.NET.Sdk.Web

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<Repository>();
builder.Services.AddHostedService<Worker>();

var app = builder.Build();
app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine($"Застосунок стартував, середовище: {app.Environment.EnvironmentName}");
    app.Lifetime.StopApplication();
});
app.Run();

public class Repository;

public class Worker(Repository repository) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine($"Worker отримав {repository.GetType().Name}");
        return Task.CompletedTask;
    }
}
