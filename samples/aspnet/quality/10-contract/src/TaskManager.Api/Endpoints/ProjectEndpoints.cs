using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;
using TaskManager.Infrastructure;

namespace TaskManager.Api.Endpoints;

public static class ProjectEndpoints
{
    public static void MapProjectEndpoints(this WebApplication app)
    {
        app.MapGet("/projects/{id:int}/report", async (int id, AppDbContext db) =>
            {
                var tasks = await db.Tasks.Where(t => t.ProjectId == id).ToListAsync();
                var open = tasks.Where(t => !t.IsDone).ToList();

                return TypedResults.Ok(
                    new ProjectReportResponse(
                        tasks.Count,
                        open.Count,
                        open.Any(t => t.Priority == Priority.High),
                        DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)
                    )
                );
            })
            .WithName("GetProjectsByIdReport");
    }
}
