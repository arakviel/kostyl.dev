#:sdk Microsoft.NET.Sdk.Web

using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHostedService<Stubborn>();
builder.Services.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromSeconds(3));

var app = builder.Build();
var watch = new Stopwatch();
app.Lifetime.ApplicationStarted.Register(() => { watch.Start(); app.Lifetime.StopApplication(); });
app.Run();
Console.WriteLine($"Зупинка тривала {watch.Elapsed.TotalSeconds:F0} с");

public class Stubborn : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromMinutes(1)); // токен не передано
        Console.WriteLine("Роботу завершено");
    }
}
