using Microsoft.EntityFrameworkCore;

namespace OutboxDemo;

public class Notification
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Message { get; set; } = "";
}

// Повідомлення, яке ще треба віддати broker
public class OutboxMessage
{
    public Guid Id { get; set; }                 // стане MessageId у RabbitMQ
    public string Payload { get; set; } = "";    // JSON команди
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

// Повідомлення, які consumer уже обробив
public class InboxMessage
{
    public Guid MessageId { get; set; }
    public string Consumer { get; set; } = "";
    public DateTime ProcessedAt { get; set; }
}

// «Результат роботи» consumer: один рядок на кожен надісланий лист
public class EmailDelivery
{
    public int Id { get; set; }
    public Guid MessageId { get; set; }
    public string To { get; set; } = "";
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<OutboxMessage> Outbox => Set<OutboxMessage>();
    public DbSet<InboxMessage> Inbox => Set<InboxMessage>();
    public DbSet<EmailDelivery> Deliveries => Set<EmailDelivery>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<OutboxMessage>().ToTable("outbox");
        model.Entity<OutboxMessage>().Property(m => m.Payload).HasColumnType("jsonb");
        // Частковий індекс: у ньому лише ще не відправлені рядки
        model.Entity<OutboxMessage>().HasIndex(m => m.CreatedAt).HasFilter("\"ProcessedAt\" IS NULL");

        model.Entity<InboxMessage>().ToTable("inbox").HasKey(m => new { m.MessageId, m.Consumer });
    }
}
