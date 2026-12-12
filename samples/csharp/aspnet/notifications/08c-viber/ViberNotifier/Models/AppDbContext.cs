using Microsoft.EntityFrameworkCore;

namespace ViberNotifier.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ViberMessage> Messages => Set<ViberMessage>();
    public DbSet<BotSubscriber> Subscribers => Set<BotSubscriber>();
    public DbSet<BotLinkToken> LinkTokens => Set<BotLinkToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ViberMessage>().Property(m => m.Status).HasConversion<string>();
        modelBuilder.Entity<ViberMessage>().HasIndex(m => new { m.Status, m.NextAttemptAt });
        modelBuilder.Entity<ViberMessage>().HasIndex(m => m.ProviderMessageId);
        modelBuilder.Entity<BotSubscriber>().HasIndex(s => s.ViberUserId).IsUnique();
        modelBuilder.Entity<BotLinkToken>().HasIndex(t => t.Token).IsUnique();
    }
}
