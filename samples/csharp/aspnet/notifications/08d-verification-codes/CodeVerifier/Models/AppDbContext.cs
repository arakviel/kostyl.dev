using Microsoft.EntityFrameworkCore;

namespace CodeVerifier.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PhoneVerification> Verifications => Set<PhoneVerification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PhoneVerification>().HasIndex(v => new { v.Phone, v.CreatedAt });
        modelBuilder.Entity<PhoneVerification>().HasIndex(v => v.RequestId);
    }
}
