#:sdk Microsoft.NET.Sdk.Web

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHostedService<First>();
builder.Services.AddHostedService<Second>();

var app = builder.Build();
app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine("ApplicationStarted");
    _ = Task.Delay(1000).ContinueWith(_ => app.Lifetime.StopApplication());
});

Console.WriteLine("Run");
app.Run();
Console.WriteLine("Exit");

public class First : IHostedService
{
    public Task StartAsync(CancellationToken token) { Console.WriteLine("First: StartAsync"); return Task.CompletedTask; }
    public Task StopAsync(CancellationToken token) { Console.WriteLine("First: StopAsync"); return Task.CompletedTask; }
}

public class Second : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("Second: ExecuteAsync почався");
        try { await Task.Delay(Timeout.Infinite, stoppingToken); }
        finally { Console.WriteLine("Second: ExecuteAsync завершився"); }
    }
}
