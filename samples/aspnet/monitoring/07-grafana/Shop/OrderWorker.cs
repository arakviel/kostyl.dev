using System.Diagnostics;

namespace Shop;

// Чотири обробники беруть замовлення з черги. Кожне замовлення триває 20–200 мс.
public sealed class OrderWorker(OrderQueue queue, OrderMetrics metrics) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Parallel.ForEachAsync(
            queue.ReadAllAsync(stoppingToken),
            new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = stoppingToken },
            async (_, token) =>
            {
                metrics.Started();
                var started = Stopwatch.GetTimestamp();

                await Task.Delay(Random.Shared.Next(20, 200), token);

                metrics.Finished(Stopwatch.GetElapsedTime(started));
            });
}
