using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace MassTransitDemo;

public class Notification
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime? EmailSentAt { get; set; }
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Три таблиці MassTransit: inbox consumer, повідомлення outbox і стан доставки
        model.AddInboxStateEntity();
        model.AddOutboxMessageEntity();
        model.AddOutboxStateEntity();
    }
}
