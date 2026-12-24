using JetBrains.Annotations;
using TaskManager.Domain;

namespace TaskManager.Api.Endpoints;

[UsedImplicitly] // екземпляри створює ASP.NET Core з тіла запиту
public record CreateTask(
    string Title,
    string Description,
    Priority Priority,
    int ProjectId,
    DateOnly? DueDate = null
);
