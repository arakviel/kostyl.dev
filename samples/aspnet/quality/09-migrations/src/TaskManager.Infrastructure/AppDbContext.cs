using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;

namespace TaskManager.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<TaskItem>()
            .Property(t => t.Title)
            .HasMaxLength(TaskItem.MaxTitleLength);

        // CONCURRENTLY не блокує запис у таблицю, доки індекс будується
        modelBuilder.Entity<TaskItem>().HasIndex(t => t.DueDate).IsCreatedConcurrently();

        modelBuilder
            .Entity<User>()
            .HasData(
                new User
                {
                    Id = 1,
                    Name = "Iryna",
                    Email = "iryna@example.com",
                }
            );

        modelBuilder.Entity<Project>().HasData(new Project { Id = 1, Name = "Website" });

        var created = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);

        modelBuilder
            .Entity<TaskItem>()
            .HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Set up the repository",
                    Description = "",
                    ProjectId = 1,
                    AssigneeId = 1,
                    CreatedAt = created,
                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Write the landing page",
                    Description = "",
                    ProjectId = 1,
                    CreatedAt = created,
                }
            );
    }
}
