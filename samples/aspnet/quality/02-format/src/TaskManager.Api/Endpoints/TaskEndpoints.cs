using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;
using TaskManager.Infrastructure;

namespace TaskManager.Api.Endpoints;

public record CreateTask(string Title, string Description, Priority Priority, int ProjectId);

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        var tasks = app.MapGroup("/tasks");

        tasks.MapGet("/", async (AppDbContext db) =>
            await db.Tasks.OrderBy(t => t.Id).ToListAsync()
        );

        tasks.MapGet("/search", async (string q, AppDbContext db) =>
            await TaskSearch.FindTitlesAsync(db, q)
        );

        tasks.MapGet("/{id:int}/assignee", async (int id, AppDbContext db) =>
        {
            var task = await db.Tasks.Include(t => t.Assignee).FirstOrDefaultAsync(t => t.Id == id);

            return task is null
                ? Results.NotFound()
                : Results.Ok(new { task.Assignee.Name, task.Assignee.Email });
        });

        tasks.MapPost("/", async (CreateTask request, AppDbContext db, ILogger<Program> logger) =>
        {
            if (!await db.Projects.AnyAsync(p => p.Id == request.ProjectId))
            {
                return Results.BadRequest("Unknown project");
            }

            var title = request.Title;
            title.Trim();

            var task = new TaskItem
            {
                Title = title,
                Description = request.Description,
                Priority = request.Priority,
                ProjectId = request.ProjectId,
                CreatedAt = DateTime.Now,
            };

            db.Tasks.Add(task);
            db.SaveChangesAsync();

            logger.LogInformation($"Task created: {task.Title}");

            return Results.Created($"/tasks/{task.Id}", task);
        });

        tasks.MapPost("/{id:int}/complete", async (int id, AppDbContext db) =>
        {
            try
            {
                var task = await db.Tasks.FindAsync(id);
                task.IsDone = true;
                task.CompletedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
                return Results.Ok(task);
            }
            catch (Exception ex)
            {
                return Results.NotFound();
            }
        });
    }
}
