using Microsoft.EntityFrameworkCore;

namespace NotificationsDemo.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<PushSubscriptionEntity> PushSubscriptions => Set<PushSubscriptionEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>().ToTable("Notifications");

        // Один endpoint не можна зберегти двічі
        modelBuilder.Entity<PushSubscriptionEntity>().HasIndex(s => s.Endpoint).IsUnique();
        modelBuilder.Entity<PushSubscriptionEntity>().HasIndex(s => s.UserId);

        // Черга на відправку: рядки, для яких PushedAt ще порожній
        modelBuilder.Entity<Notification>().HasIndex(n => n.PushedAt);

        // Покриває вибірку всіх нотифікацій користувача з пагінацією:
        // WHERE UserId = @userId ORDER BY CreatedAt DESC (а також фільтр лише за UserId)
        modelBuilder.Entity<Notification>()
            .HasIndex(n => new { n.UserId, n.CreatedAt })
            .IsDescending(false, true);

        // Покриває підрахунок і вибірку непрочитаних нотифікацій із пагінацією:
        // WHERE UserId = @userId AND IsRead = 0 ORDER BY CreatedAt DESC
        modelBuilder.Entity<Notification>()
            .HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt })
            .IsDescending(false, false, true);
    }
}
