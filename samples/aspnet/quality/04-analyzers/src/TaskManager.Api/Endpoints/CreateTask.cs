using TaskManager.Domain;

namespace TaskManager.Api.Endpoints;

public record CreateTask(string Title, string Description, Priority Priority, int ProjectId);
