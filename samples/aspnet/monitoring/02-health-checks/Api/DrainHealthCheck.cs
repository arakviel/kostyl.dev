using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Api;

// Якщо існує файл /tmp/drain, копія повідомляє, що не готова приймати запити.
public sealed class DrainHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var result = File.Exists("/tmp/drain")
            ? HealthCheckResult.Unhealthy("Копію виведено з роботи")
            : HealthCheckResult.Healthy();

        return Task.FromResult(result);
    }
}
