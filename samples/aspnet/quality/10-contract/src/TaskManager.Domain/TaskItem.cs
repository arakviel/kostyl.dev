namespace TaskManager.Domain;

public class TaskItem
{
    public const int MaxTitleLength = 100;

    public int Id { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    public Priority Priority { get; init; }

    public bool IsDone { get; set; }

    public required DateTime CreatedAt { get; init; }

    public DateTime? CompletedAt { get; set; }

    public DateOnly? DueDate { get; init; }

    public int ProjectId { get; init; }

    public int? AssigneeId { get; init; }

    public User? Assignee { get; init; }
}
