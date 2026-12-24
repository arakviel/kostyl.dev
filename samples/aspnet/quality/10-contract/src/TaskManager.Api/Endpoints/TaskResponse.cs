using JetBrains.Annotations;
using TaskManager.Domain;

namespace TaskManager.Api.Endpoints;

[UsedImplicitly(ImplicitUseTargetFlags.Members)] // властивості читає серіалізатор
public sealed record TaskResponse(
    int Id,
    string Title,
    string Description,
    Priority Priority,
    bool IsDone,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    DateOnly? DueDate,
    int ProjectId,
    int? AssigneeId
)
{
    public static TaskResponse From(TaskItem task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.Priority,
            task.IsDone,
            task.CreatedAt,
            task.CompletedAt,
            task.DueDate,
            task.ProjectId,
            task.AssigneeId
        );
}
