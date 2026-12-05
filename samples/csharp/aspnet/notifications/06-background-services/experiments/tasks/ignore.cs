#:sdk Microsoft.NET.Sdk.Web

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.Configure<HostOptions>(o =>
    o.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
builder.Services.AddHostedService<Faulty>();

var app = builder.Build();
app.Lifetime.ApplicationStarted.Register(() => _ = Task.Delay(3000).ContinueWith(_ =>
{
    Console.WriteLine("Через 3 секунди застосунок ще працює");
    app.Lifetime.StopApplication();
}));
app.Run();

public class Faulty : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(1000, stoppingToken);
        Console.WriteLine("Зараз буде виняток");
        throw new InvalidOperationException("Поштовий сервер недоступний");
    }
}
