#:sdk Microsoft.NET.Sdk.Web

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<Repository>();
builder.Services.AddHostedService<Worker>();

var app = builder.Build();
app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine($"Застосунок стартував, середовище: {app.Environment.EnvironmentName}");
    //sapp.Lifetime.StopApplication();
});
app.Run();

public class Repository
{
    public Guid Id = Guid.CreateVersion7();
}

//public class Worker(IServiceScopeFactory factory) : BackgroundService
public class Worker(Repository repository) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int i = 0;
        while(i < 3)
        {
            //await using var scope = factory.CreateAsyncScope();
            //var repository = scope.ServiceProvider.GetRequiredService<Repository>();
            Console.WriteLine($"Worker отримав Repository Id = {repository.Id}");
            i++;
        }
    }
}
