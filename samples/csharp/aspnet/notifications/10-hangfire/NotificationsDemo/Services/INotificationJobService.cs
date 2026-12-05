using Hangfire;

namespace NotificationsDemo.Services;

public interface INotificationJobService
{
    [Queue("critical")]
    [AutomaticRetry(Attempts = 0)]
    Task SendUrgentNotificationAsync(int userId, string message);

    [Queue("default")]
    Task SendDelayedReminderAsync(int userId, string message);

    [Queue("default")]
    Task PrepareReportAsync(int userId, string reportCode);

    [Queue("default")]
    Task SendReportReadyAsync(int userId, string reportCode);

    [Queue("default")]
    [AutomaticRetry(Attempts = 2, DelaysInSeconds = [1, 2], OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    Task SendWithRetryDemoAsync(string target);

    [Queue("low")]
    [DisableConcurrentExecution(timeoutInSeconds: 60)]
    Task CleanupOldNotificationsAsync(CancellationToken cancellationToken);
}
