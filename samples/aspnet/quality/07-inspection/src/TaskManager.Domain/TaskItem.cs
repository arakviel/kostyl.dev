using Microsoft.EntityFrameworkCore;

namespace TaskManager.Domain;

[Index(nameof(ProjectId))]
public class TaskItem
{
    public int Id { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    public Priority Priority { get; init; }

    public bool IsDone { get; set; }

    public DateTime CreatedAt { get; init; }

    public DateTime? CompletedAt { get; set; }

    public int ProjectId { get; init; }

    public int? AssigneeId { get; init; }

    public User? Assignee { get; init; }
}
