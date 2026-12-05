using NotificationsDemo.Models;

namespace NotificationsDemo.Services;

// Імітує події системи: кожні кілька секунд створює нотифікацію і віддає її в SSE
public class NotificationSimulator(
    IServiceScopeFactory scopeFactory,
    NotificationBroadcaster broadcaster,
    IConfiguration configuration,
    ILogger<NotificationSimulator> logger) : BackgroundService
{
    private static readonly (string Type, string Message)[] Events =
    [
        ("like", "Олена вподобала вашу публікацію"),
        ("comment", "Іван прокоментував ваше фото"),
        ("follow", "Марія підписалась на вас"),
    ];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("Simulator:Enabled", true))
            return;

        var period = TimeSpan.FromSeconds(configuration.GetValue("Simulator:PeriodSeconds", 10));
        using var timer = new PeriodicTimer(period);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await CreateNotificationAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Помилка однієї ітерації не повинна зупиняти ні цикл, ні застосунок
                logger.LogError(ex, "Не вдалося створити нотифікацію");
            }
        }
    }

    private async Task CreateNotificationAsync(CancellationToken cancellationToken)
    {
        var (type, message) = Events[Random.Shared.Next(Events.Length)];

        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var notification = new Notification { UserId = 1, Type = type, Message = message };
        db.Notifications.Add(notification);
        await db.SaveChangesAsync(cancellationToken);

        broadcaster.Broadcast(notification.UserId, new NotificationResponse(
            notification.Id, type, message, null, false, notification.CreatedAt));

        logger.LogInformation("Симульовано нотифікацію {Id}: {Type}", notification.Id, type);
    }
}
