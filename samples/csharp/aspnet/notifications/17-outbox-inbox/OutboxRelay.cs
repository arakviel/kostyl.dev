using System.Text.Json;
using Messaging;
using Microsoft.EntityFrameworkCore;

namespace OutboxDemo;

public sealed class OutboxRelay(
    IServiceScopeFactory scopes,
    RabbitPublisher publisher,
    IConfiguration configuration,
    ILogger<OutboxRelay> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (await ProcessBatchAsync(stoppingToken) > 0) continue; // є ще робота
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning("Relay: {Error}", ex.Message);
            }

            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
        }
    }

    private async Task<int> ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        // FOR UPDATE блокує вибрані рядки, SKIP LOCKED пропускає ті, що вже взяв інший relay
        var query = configuration.GetValue("Relay:Locking", true)
            ? db.Outbox.FromSql($"""
                SELECT * FROM outbox
                WHERE "ProcessedAt" IS NULL
                ORDER BY "CreatedAt"
                LIMIT 20
                FOR UPDATE SKIP LOCKED
                """)
            : db.Outbox.Where(m => m.ProcessedAt == null).OrderBy(m => m.CreatedAt).Take(20);

        var batch = await query.ToListAsync(ct);

        foreach (var message in batch)
        {
            var command = JsonSerializer.Deserialize<EmailRequested>(message.Payload)!;
            await publisher.PublishAsync(Topology.Commands, Topology.EmailKey, command, message.Id,
                mandatory: true, ct);
            message.ProcessedAt = DateTime.UtcNow;
        }

        // Лише для досліду: «падіння» після publish, але до commit
        if (batch.Count > 0 && configuration.GetValue("Relay:CrashAfterPublish", false))
        {
            logger.LogCritical("Падіння після publish {Count} повідомлень", batch.Count);
            Environment.Exit(1);
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return batch.Count;
    }
}
