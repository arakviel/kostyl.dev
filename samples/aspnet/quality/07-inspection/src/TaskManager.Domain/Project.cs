namespace TaskManager.Domain;

public class Project
{
    public int Id { get; init; }

    public required string Name { get; init; }

    public ICollection<TaskItem> Tasks { get; init; } = [];
}
