#:sdk Microsoft.NET.Sdk.Web

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHostedService<Faulty>();

var app = builder.Build();
app.Lifetime.ApplicationStopping.Register(() => Console.WriteLine("ApplicationStopping"));
app.Run();
Console.WriteLine("Процес завершується");

public class Faulty : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(1000, stoppingToken);
        throw new InvalidOperationException("Поштовий сервер недоступний");
    }
}
