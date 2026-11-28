using Microsoft.EntityFrameworkCore;

namespace RbacAbacRebacDemo.Security;

public class RebacService(AppDbContext db)
{
    // Які відношення задовольняють вимогу:
    // якщо потрібен "viewer", підходять "viewer", "editor" і "owner".
    private static readonly Dictionary<string, string[]> SatisfiedBy = new()
    {
        ["viewer"] = ["viewer", "editor", "owner"],
        ["editor"] = ["editor", "owner"],
        ["owner"]  = ["owner"]
    };

    public async Task<bool> CheckAsync(
        string userId,
        string resourceType,
        string resourceId,
        string requiredRelation)
    {
        var allowedRelations = SatisfiedBy.TryGetValue(requiredRelation, out var list)
            ? list
            : [requiredRelation];

        // 1. Прямий доступ: document:1#owner@user:bob
        var hasDirect = await db.AuthorizationTuples.AnyAsync(t =>
            t.ResourceType == resourceType &&
            t.ResourceId == resourceId &&
            allowedRelations.Contains(t.Relation) &&
            t.SubjectType == "user" &&
            t.SubjectId == userId);

        if (hasDirect)
            return true;

        // 2. Непрямий доступ через групи/команди, до яких входить користувач
        var memberships = await db.AuthorizationTuples
            .Where(t => t.SubjectType == "user" && t.SubjectId == userId)
            .Select(t => new { t.ResourceType, t.ResourceId, t.Relation })
            .ToListAsync();

        foreach (var m in memberships)
        {
            var viaGroup = await db.AuthorizationTuples.AnyAsync(t =>
                t.ResourceType == resourceType &&
                t.ResourceId == resourceId &&
                allowedRelations.Contains(t.Relation) &&
                t.SubjectType == m.ResourceType &&
                t.SubjectId == m.ResourceId &&
                (t.SubjectRelation == null || t.SubjectRelation == m.Relation));

            if (viaGroup)
                return true;
        }

        return false;
    }
}
