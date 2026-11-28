using Microsoft.EntityFrameworkCore;

namespace RbacAbacRebacDemo;

public class AppUser
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "viewer"; // admin | editor | viewer
    public string Department { get; set; } = "engineering";
    public string Clearance { get; set; } = "public"; // public | internal | confidential | secret
}

public class Document
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string OwnerId { get; set; } = "";
    public string Status { get; set; } = "draft"; // draft | review | published
    public string Department { get; set; } = "engineering";
    public bool IsPublic { get; set; }
    public string Sensitivity { get; set; } = "internal"; // public | internal | confidential | secret
}

/// <summary>
/// Кортеж відносин у стилі Google Zanzibar: resource#relation@subject.
/// Приклад: document:1#viewer@team:engineering#member
/// </summary>
public class AuthorizationTuple
{
    public int Id { get; set; }
    public string ResourceType { get; set; } = "";
    public string ResourceId { get; set; } = "";
    public string Relation { get; set; } = "";
    public string SubjectType { get; set; } = "";
    public string SubjectId { get; set; } = "";
    public string? SubjectRelation { get; set; }
}

public record UpdateDocumentRequest(string Title, string Content);
public record ShareDocumentRequest(string SubjectType, string SubjectId, string Relation, string? SubjectRelation = null);

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<AuthorizationTuple> AuthorizationTuples => Set<AuthorizationTuple>();

    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any())
            return;

        db.Users.AddRange(
            new AppUser
            {
                Id = "alice",
                Email = "alice@corp.local",
                Role = "admin",
                Department = "engineering",
                Clearance = "secret"
            },
            new AppUser
            {
                Id = "bob",
                Email = "bob@corp.local",
                Role = "editor",
                Department = "engineering",
                Clearance = "internal"
            },
            new AppUser
            {
                Id = "carol",
                Email = "carol@corp.local",
                Role = "viewer",
                Department = "finance",
                Clearance = "confidential"
            },
            new AppUser
            {
                Id = "dave",
                Email = "dave@corp.local",
                Role = "viewer",
                Department = "engineering",
                Clearance = "public"
            });

        db.Documents.AddRange(
            new Document
            {
                Id = 1,
                Title = "Архітектура API",
                Content = "Чернетка технічної специфікації.",
                OwnerId = "bob",
                Status = "draft",
                Department = "engineering",
                IsPublic = false,
                Sensitivity = "internal"
            },
            new Document
            {
                Id = 2,
                Title = "Публічний довідник",
                Content = "Інструкція для зовнішніх користувачів.",
                OwnerId = "bob",
                Status = "published",
                Department = "engineering",
                IsPublic = true,
                Sensitivity = "public"
            },
            new Document
            {
                Id = 3,
                Title = "Фінансовий звіт Q4",
                Content = "Показники відділу фінансів.",
                OwnerId = "carol",
                Status = "review",
                Department = "finance",
                IsPublic = false,
                Sensitivity = "confidential"
            },
            new Document
            {
                Id = 4,
                Title = "Ключі шифрування",
                Content = "Регламент ротації секретів.",
                OwnerId = "alice",
                Status = "published",
                Department = "engineering",
                IsPublic = false,
                Sensitivity = "secret"
            });

        db.AuthorizationTuples.AddRange(
            // Членство в команді engineering
            new AuthorizationTuple
            {
                ResourceType = "team",
                ResourceId = "engineering",
                Relation = "member",
                SubjectType = "user",
                SubjectId = "bob"
            },
            new AuthorizationTuple
            {
                ResourceType = "team",
                ResourceId = "engineering",
                Relation = "member",
                SubjectType = "user",
                SubjectId = "dave"
            },
            // Пряме володіння документами
            new AuthorizationTuple
            {
                ResourceType = "document",
                ResourceId = "1",
                Relation = "owner",
                SubjectType = "user",
                SubjectId = "bob"
            },
            new AuthorizationTuple
            {
                ResourceType = "document",
                ResourceId = "3",
                Relation = "owner",
                SubjectType = "user",
                SubjectId = "carol"
            },
            // Груповий доступ: учасники team:engineering можуть читати document:1
            new AuthorizationTuple
            {
                ResourceType = "document",
                ResourceId = "1",
                Relation = "viewer",
                SubjectType = "team",
                SubjectId = "engineering",
                SubjectRelation = "member"
            });

        db.SaveChanges();
    }
}
