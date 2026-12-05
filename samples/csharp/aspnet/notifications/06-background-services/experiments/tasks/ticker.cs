#:sdk Microsoft.NET.Sdk.Web

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Ticker>();
builder.Build().Run();

public class Ticker(IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        var tick = 0;

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            Console.WriteLine($"Тік {++tick}");
            if (tick == 3) break;
        }

        lifetime.StopApplication();
    }
}
