namespace NexusManagement.Domain.Entities;

public class TaskActivity
{
    public int Id { get; set; }

    public int TaskId { get; set; }
    public TaskItem? Task { get; set; }

    public string ActorId { get; set; } = string.Empty;
    public AppUser? Actor { get; set; }

    public TaskActivityType Type { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}