using Microsoft.EntityFrameworkCore;

namespace SmsNotifier.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<OutgoingSms> Messages => Set<OutgoingSms>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var sms = modelBuilder.Entity<OutgoingSms>();
        sms.Property(s => s.Status).HasConversion<string>();
        sms.HasIndex(s => new { s.Status, s.NextAttemptAt });        // вибірка черги
        sms.HasIndex(s => new { s.Provider, s.ProviderMessageId });  // пошук за звітом про доставку
    }
}
