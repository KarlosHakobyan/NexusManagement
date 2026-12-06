
namespace NexusManagement.Domain.Entities;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public WorkItemStatus Status { get; set; } =
        WorkItemStatus.Todo;

    public TaskPriority Priority { get; set; } =
        TaskPriority.Medium;

    public DateTime CreatedAtUtc { get; set; } =
        DateTime.UtcNow;

    public DateTime? DueDateUtc { get; set; }

    public int ProjectId { get; set; }

    public Project? Project { get; set; }

    public string? AssigneeId { get; set; }

    public AppUser? Assignee { get; set; }

    // REVIEW

    public string? ReviewedById { get; set; }

    public AppUser? ReviewedBy { get; set; }

    public DateTime? SubmittedForReviewAtUtc { get; set; }

    public DateTime? ReviewedAtUtc { get; set; }

    public string? ReviewComment { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    // ARCHIVE

    public bool IsArchived { get; set; }

    public DateTime? ArchivedAtUtc { get; set; }

    // SOFT DELETE / TRASH

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedById { get; set; }

    // HISTORY

    public ICollection<TaskActivity> Activities { get; set; } =
        new List<TaskActivity>();

    public ICollection<TaskComment> Comments { get; set; } =
        new List<TaskComment>();
}
