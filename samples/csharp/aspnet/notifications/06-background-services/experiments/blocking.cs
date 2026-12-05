#:sdk Microsoft.NET.Sdk.Web

using System.Diagnostics;

var watch = Stopwatch.StartNew();
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHostedService<Slow>();

var app = builder.Build();
app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine($"Застосунок стартував через {watch.Elapsed.TotalSeconds:F0} с");
    app.Lifetime.StopApplication();
});
app.Run();

public class Slow : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Thread.Sleep(5000); // синхронна робота до першого await
        await Task.CompletedTask;
    }
}
