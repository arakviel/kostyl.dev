using Microsoft.EntityFrameworkCore;
using TelegramNotifier.Models;

namespace TelegramNotifier.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<NotificationCampaign> NotificationCampaigns => Set<NotificationCampaign>();
    public DbSet<CampaignBatch> CampaignBatches => Set<CampaignBatch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasIndex(u => u.TelegramChatId);
        modelBuilder.Entity<NotificationCampaign>().Property(c => c.Status).HasConversion<string>();
    }
}
