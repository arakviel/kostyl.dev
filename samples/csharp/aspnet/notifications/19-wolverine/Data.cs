using Microsoft.EntityFrameworkCore;

namespace WolverineDemo;

public class Notification
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Email { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime? EmailSentAt { get; set; }
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Notification> Notifications => Set<Notification>();
}
