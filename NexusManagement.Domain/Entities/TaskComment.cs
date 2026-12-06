namespace NexusManagement.Domain.Entities;

public class TaskComment
{
    public int Id { get; set; }

    public int TaskId { get; set; }
    public TaskItem? Task { get; set; }

    public string AuthorId { get; set; } = string.Empty;
    public AppUser? Author { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}