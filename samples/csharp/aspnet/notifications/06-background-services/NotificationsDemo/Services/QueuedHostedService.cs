namespace NotificationsDemo.Services;

// Бере задачі з черги по одній і виконує кожну у власному scope
public class QueuedHostedService(
    IBackgroundTaskQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<QueuedHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var task in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                await task(scope.ServiceProvider, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Фонова задача завершилась помилкою");
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken); // скасовує stoppingToken і чекає ExecuteAsync

        if (queue.Count > 0)
            logger.LogWarning("Втрачено задач із черги: {Count}", queue.Count);
    }
}
