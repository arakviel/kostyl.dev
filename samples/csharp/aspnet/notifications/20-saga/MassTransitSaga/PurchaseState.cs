using MassTransit;
using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MassTransitSaga;

// Стан одного процесу купівлі: один рядок у базі
public class PurchaseState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }          // тут це OrderId
    public string CurrentState { get; set; } = "";
    public string Email { get; set; } = "";
    public string Course { get; set; } = "";
    public decimal Amount { get; set; }
    public string? FailureReason { get; set; }
}

public class PurchaseStateMap : SagaClassMap<PurchaseState>
{
    protected override void Configure(EntityTypeBuilder<PurchaseState> entity, ModelBuilder model)
    {
        entity.ToTable("purchases");
        entity.Property(s => s.CurrentState).HasMaxLength(64);
    }
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PurchaseState> Purchases => Set<PurchaseState>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        new PurchaseStateMap().Configure(model);
        model.AddInboxStateEntity();
        model.AddOutboxMessageEntity();
        model.AddOutboxStateEntity();
    }
}
