using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;
using TaskManager.Infrastructure;

namespace TaskManager.Api.Endpoints;

public static class DigestEndpoints
{
    public static void MapDigestEndpoints(this WebApplication app)
    {
        app.MapGet("/digest", async (AppDbContext db, ILogger<Program> logger) =>
            {
                var today = DateTime.UtcNow.Date;

                var titles = await db
                    .Tasks.Where(t =>
                        !t.IsDone && t.Priority == Priority.High && t.CreatedAt < today
                    )
                    .Select(t => t.Title)
                    .ToListAsync();

                logger.LogInformation("Digest built: {Count} tasks", titles.Count);

                var text = new StringBuilder();
                if (
                    titles.Exists(title =>
                        title.Contains("release", StringComparison.OrdinalIgnoreCase)
                    )
                )
                {
                    text.AppendLine("RELEASE");
                }

                foreach (var title in titles)
                {
                    text.Append("! ").AppendLine(title);
                }

                return Results.Text(text.ToString());
            })
            .WithName("GetDigest")
            // Results.Text не описує себе, тому тип відповіді вказано вручну
            .Produces<string>(StatusCodes.Status200OK, "text/plain");
    }
}
