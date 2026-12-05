using Quartz;

namespace NotificationsDemo.Jobs;

public class RetryDemoJob(ILogger<RetryDemoJob> logger) : IJob
{
    private static int _attempts;

    public ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        var attempt = Interlocked.Increment(ref _attempts);
        logger.LogInformation(
            "RetryDemoJob: запуск #{Attempt} (RetryAttempt={RetryAttempt})",
            attempt, context.RetryAttempt);

        // Імітуємо 2 тимчасові збої перед успішним виконанням
        if (attempt % 3 != 0)
            throw new InvalidOperationException("Тимчасова помилка зовнішнього сервісу");

        logger.LogInformation("RetryDemoJob виконано успішно на спробі #{Attempt}", attempt);
        return ValueTask.CompletedTask;
    }
}
