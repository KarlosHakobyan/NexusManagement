namespace NexusManagement.Domain.Entities;

public enum WorkItemStatus
{
    Todo = 0,
    InProgress = 1,
    Done = 2,
    InReview = 3,
    ChangesRequested = 4
}

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public enum TaskActivityType
{
    Created = 0,
    Assigned = 1,
    StatusChanged = 2,
    PriorityChanged = 3,
    DeadlineChanged = 4,
    SubmittedForReview = 5,
    ReviewApproved = 6,
    ChangesRequested = 7,
    MovedToTrash = 8,
    RestoredFromTrash = 9,
    Archived = 10,
    RestoredFromArchive = 11,
    CommentAdded = 12
}