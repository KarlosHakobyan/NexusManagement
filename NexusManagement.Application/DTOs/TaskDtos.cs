
using NexusManagement.Domain.Entities;

namespace NexusManagement.Application.DTOs;

// Main task information
public record TaskDto(
    int Id,
    string Title,
    string Description,
    WorkItemStatus Status,
    TaskPriority Priority,
    int ProjectId,
    string? AssigneeId,
    string? AssigneeName,
    DateTime? DueDateUtc,
    DateTime CreatedAtUtc,
    bool IsArchived,
    bool IsDeleted,
    string? ReviewedById,
    string? ReviewedByName,
    DateTime? SubmittedForReviewAtUtc,
    DateTime? ReviewedAtUtc,
    string? ReviewComment,
    DateTime? CompletedAtUtc);

// Create task
public record CreateTaskRequest(
    string Title,
    string Description,
    TaskPriority Priority,
    int ProjectId,
    string? AssigneeId,
    DateTime? DueDateUtc);

// Update task information by manager
public record UpdateTaskRequest(
    string Title,
    string Description,
    WorkItemStatus Status,
    TaskPriority Priority,
    string? AssigneeId,
    DateTime? DueDateUtc);

// Assign task
public record AssignTaskRequest(
    string? AssigneeId);

// Change task status
public record ChangeTaskStatusRequest(
    WorkItemStatus Status);

// Submit task for review
public record SubmitTaskForReviewRequest(
    string? Comment);

// Review task
public record ReviewTaskRequest(
    bool Approved,
    string? Comment);

// Add comment
public record AddTaskCommentRequest(
    string Content);

// Comment response
public record TaskCommentDto(
    int Id,
    int TaskItemId,
    string AuthorId,
    string AuthorName,
    string Content,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

// Activity response
public record TaskActivityDto(
    int Id,
    int TaskItemId,
    string ActorId,
    string ActorName,
    TaskActivityType Type,
    string Description,
    DateTime CreatedAtUtc);

// Task details
public record TaskDetailsDto(
    TaskDto Task,
    IReadOnlyList<TaskCommentDto> Comments,
    IReadOnlyList<TaskActivityDto> Activities);

// Task board filters
public record TaskBoardFilter(
    int? ProjectId = null,
    string? AssigneeId = null,
    TaskPriority? Priority = null,
    bool IncludeArchived = false,
    bool IncludeDeleted = false);
