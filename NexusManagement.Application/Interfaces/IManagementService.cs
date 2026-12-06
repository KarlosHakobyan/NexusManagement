using NexusManagement.Application.DTOs;

namespace NexusManagement.Application.Interfaces;

public interface IManagementService
{
    // PROJECTS

    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync();

    Task<ProjectDto> CreateProjectAsync(
        CreateProjectRequest request,
        string ownerId);

    Task<ProjectDto> UpdateProjectAsync(
        int id,
        UpdateProjectRequest request);

    Task DeleteProjectAsync(int id);

    // TASKS - EXISTING

    Task<IReadOnlyList<TaskDto>> GetTasksAsync();

    Task<TaskDto> CreateTaskAsync(
        CreateTaskRequest request);

    Task<TaskDto> UpdateTaskAsync(
        int id,
        UpdateTaskRequest request);

    Task DeleteTaskAsync(int id);

    // TASKS - BOARD

    Task<IReadOnlyList<TaskDto>> GetTaskBoardAsync(
        string userId,
        bool isManager,
        TaskBoardFilter filter);

    Task<TaskDetailsDto> GetTaskDetailsAsync(
        int id,
        string userId,
        bool isManager);

    // TASK ASSIGNMENT

    Task<TaskDto> AssignTaskAsync(
        int id,
        AssignTaskRequest request,
        string actorId);

    // TASK STATUS

    Task<TaskDto> ChangeTaskStatusAsync(
        int id,
        ChangeTaskStatusRequest request,
        string userId);

    // TASK REVIEW

    Task<TaskDto> SubmitTaskForReviewAsync(
        int id,
        SubmitTaskForReviewRequest request,
        string userId);

    Task<TaskDto> ReviewTaskAsync(
        int id,
        ReviewTaskRequest request,
        string reviewerId);

    // TASK TRASH

    Task MoveTaskToTrashAsync(
        int id,
        string actorId);

    Task RestoreTaskFromTrashAsync(int id);

    Task PermanentlyDeleteTaskAsync(int id);

    // TASK ARCHIVE

    Task RestoreTaskFromArchiveAsync(int id);

    // TASK COMMENTS

    Task<TaskCommentDto> AddTaskCommentAsync(
        int taskId,
        AddTaskCommentRequest request,
        string authorId);

    // USERS

    Task<IReadOnlyList<UserDto>> GetUsersAsync();

    // ADMIN USER MANAGEMENT

    Task<AdminUserDto> GetUserDetailsAsync(string userId);

    Task SetUserBlockedAsync(
        string userId,
        bool isBlocked,
        string currentAdminId);

    Task ChangeUserRoleAsync(
        string userId,
        ChangeUserRoleRequest request,
        string currentAdminId);

    Task DeleteUserAsync(
        string userId,
        string currentAdminId);

    // NOTIFICATIONS

    Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(
        string userId);

    Task MarkNotificationReadAsync(
        int id,
        string userId);

    // CHAT

    Task<ChatMessageDto> SaveChatMessageAsync(
        string senderId,
        string senderName,
        string message);

    Task<IReadOnlyList<ChatMessageDto>> GetRecentMessagesAsync();
}