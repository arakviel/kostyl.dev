using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace RateLimitingDemo;

public class UserAccount
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Plan { get; set; } = "free"; // free | pro | enterprise
    public string Role { get; set; } = "user"; // user | admin
}

public class ApiKeyRecord
{
    public int Id { get; set; }
    public string Prefix { get; set; } = "";
    public string KeyHash { get; set; } = "";
    public string OwnerEmail { get; set; } = "";
    public string Plan { get; set; } = "free";
    public bool IsRevoked { get; set; }
}

public record LoginRequest(string Email, string Password);

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<ApiKeyRecord> ApiKeys => Set<ApiKeyRecord>();

    public static string HashSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexStringLower(bytes);
    }

    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any())
            return;

        db.Users.AddRange(
            new UserAccount
            {
                Email = "free@demo.local",
                PasswordHash = HashSha256("Pass123!"),
                Plan = "free",
                Role = "user"
            },
            new UserAccount
            {
                Email = "pro@demo.local",
                PasswordHash = HashSha256("Pass123!"),
                Plan = "pro",
                Role = "user"
            },
            new UserAccount
            {
                Email = "admin@demo.local",
                PasswordHash = HashSha256("Admin123!"),
                Plan = "enterprise",
                Role = "admin"
            });

        // Демо-ключі у форматі з лекції про API Keys (зберігаємо лише SHA-256 хеш)
        db.ApiKeys.AddRange(
            new ApiKeyRecord
            {
                Prefix = "sk_test_free",
                KeyHash = HashSha256("sk_test_free_demo_key_001"),
                OwnerEmail = "free@demo.local",
                Plan = "free"
            },
            new ApiKeyRecord
            {
                Prefix = "sk_test_pro",
                KeyHash = HashSha256("sk_test_pro_demo_key_002"),
                OwnerEmail = "pro@demo.local",
                Plan = "pro"
            });

        db.SaveChanges();
    }
}
