using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;
using TaskManager.Infrastructure;

namespace TaskManager.Api.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        var tasks = app.MapGroup("/tasks");

        tasks.MapGet("/", GetAllAsync).WithName("GetTasks");
        tasks.MapGet("/search", SearchAsync).WithName("GetTasksSearch");
        tasks
            .MapGet("/{id:int}/assignee", GetAssigneeAsync)
            .WithName("GetTasksByIdAssignee")
            .ProducesProblem(StatusCodes.Status404NotFound);
        tasks.MapPost("/", CreateAsync).WithName("PostTasks");
        tasks
            .MapPost("/{id:int}/complete", CompleteAsync)
            .WithName("PostTasksByIdComplete")
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Task<List<TaskResponse>> GetAllAsync(AppDbContext db) =>
        db.Tasks.OrderBy(t => t.Id).Select(t => TaskResponse.From(t)).ToListAsync();

    private static Task<IReadOnlyList<string>> SearchAsync(string q, AppDbContext db) =>
        TaskSearch.FindTitlesAsync(db, q);

    private static async Task<Results<Ok<AssigneeResponse>, NotFound>> GetAssigneeAsync(
        int id,
        AppDbContext db
    )
    {
        var task = await db.Tasks.Include(t => t.Assignee).FirstOrDefaultAsync(t => t.Id == id);

        if (task?.Assignee is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(new AssigneeResponse(task.Assignee.Name, task.Assignee.Email));
    }

    private static async Task<Results<Created<TaskResponse>, ValidationProblem>> CreateAsync(
        CreateTask request,
        AppDbContext db,
        ILogger<Program> logger
    )
    {
        if (!await db.Projects.AnyAsync(p => p.Id == request.ProjectId))
        {
            return Invalid("projectId", "Unknown project");
        }

        var title = request.Title.Trim();

        if (title.Length is 0 or > TaskItem.MaxTitleLength)
        {
            return Invalid("title", "Title must contain 1-100 characters");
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

        return TypedResults.Created($"/tasks/{task.Id}", TaskResponse.From(task));
    }

    private static ValidationProblem Invalid(string field, string message) =>
        TypedResults.ValidationProblem(
            new Dictionary<string, string[]>(StringComparer.Ordinal) { [field] = [message] }
        );

    private static async Task<Results<Ok<TaskResponse>, NotFound>> CompleteAsync(
        int id,
        AppDbContext db
    )
    {
        var task = await db.Tasks.FindAsync(id);
        if (task is null)
        {
            return TypedResults.NotFound();
        }

        task.IsDone = true;
        task.CompletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return TypedResults.Ok(TaskResponse.From(task));
    }
}
