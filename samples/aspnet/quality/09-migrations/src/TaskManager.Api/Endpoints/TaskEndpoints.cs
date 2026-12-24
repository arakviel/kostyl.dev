using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;
using TaskManager.Infrastructure;

namespace TaskManager.Api.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        var tasks = app.MapGroup("/tasks");

        tasks
            .MapGet("/", async (AppDbContext db) => await db.Tasks.OrderBy(t => t.Id).ToListAsync())
            .WithName("GetTasks");

        tasks
            .MapGet("/search", async (string q, AppDbContext db) =>
                await TaskSearch.FindTitlesAsync(db, q)
            )
            .WithName("GetTasksSearch");

        tasks
            .MapGet("/{id:int}/assignee", async (int id, AppDbContext db) =>
            {
                var task = await db
                    .Tasks.Include(t => t.Assignee)
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (task?.Assignee is null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(new { task.Assignee.Name, task.Assignee.Email });
            })
            .WithName("GetTasksByIdAssignee");

        tasks
            .MapPost("/", async (CreateTask request, AppDbContext db, ILogger<Program> logger) =>
            {
                if (!await db.Projects.AnyAsync(p => p.Id == request.ProjectId))
                {
                    return Results.BadRequest("Unknown project");
                }

                var title = request.Title.Trim();

                if (title.Length is 0 or > TaskItem.MaxTitleLength)
                {
                    return Results.BadRequest("Title must contain 1-100 characters");
                }

                var task = new TaskItem
                {
                    Title = title,
                    Description = request.Description,
                    Priority = request.Priority,
                    ProjectId = request.ProjectId,
                    DueDate = request.DueDate,
                    CreatedAt = DateTime.UtcNow,
                };

                db.Tasks.Add(task);
                await db.SaveChangesAsync();

                logger.LogInformation("Task created: {Title}", task.Title);

                return Results.Created($"/tasks/{task.Id}", task);
            })
            .WithName("PostTasks");

        tasks
            .MapPost("/{id:int}/complete", async (int id, AppDbContext db) =>
            {
                var task = await db.Tasks.FindAsync(id);
                if (task is null)
                {
                    return Results.NotFound();
                }

                task.IsDone = true;
                task.CompletedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();

                return Results.Ok(task);
            })
            .WithName("PostTasksByIdComplete");
    }
}
