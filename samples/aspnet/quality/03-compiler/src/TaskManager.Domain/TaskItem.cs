using Microsoft.EntityFrameworkCore;

namespace TaskManager.Domain;

[Index(nameof(ProjectId))]
public class TaskItem
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public required string Description { get; set; }

    public Priority Priority { get; set; }

    public bool IsDone { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int ProjectId { get; set; }

    public int? AssigneeId { get; set; }

    public User? Assignee { get; set; }
}
