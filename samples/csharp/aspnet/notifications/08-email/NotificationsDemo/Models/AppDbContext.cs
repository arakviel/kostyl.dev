using Microsoft.EntityFrameworkCore;

namespace NotificationsDemo.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<OutgoingEmail> Emails => Set<OutgoingEmail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>().ToTable("Notifications");

        modelBuilder.Entity<OutgoingEmail>().HasIndex(e => new { e.Status, e.NextAttemptAt });
        modelBuilder.Entity<OutgoingEmail>().Property(e => e.Status).HasConversion<string>();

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
