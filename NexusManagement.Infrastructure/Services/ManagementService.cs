using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexusManagement.Application.DTOs;
using NexusManagement.Application.Interfaces;
using NexusManagement.Domain.Entities;
using NexusManagement.Infrastructure.Data;

namespace NexusManagement.Infrastructure.Services;

public class ManagementService(
    AppDbContext db,
    UserManager<AppUser> users,
    RoleManager<IdentityRole> roles) : IManagementService
{
    // =========================================================
    // PROJECTS
    // =========================================================

    public async Task<IReadOnlyList<ProjectDto>> GetProjectsAsync()
    {
        return await db.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.Tasks)
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => new ProjectDto(
                p.Id,
                p.Name,
                p.Description,
                p.CreatedAtUtc,
                p.DueDateUtc,
                p.OwnerId,
                p.Owner != null ? p.Owner.FullName : "",
                p.Tasks.Count))
            .ToListAsync();
    }

    public async Task<ProjectDto> CreateProjectAsync(
        CreateProjectRequest request,
        string ownerId)
    {
        var ownerExists = await users.Users
            .AnyAsync(u => u.Id == ownerId);

        if (!ownerExists)
            throw new KeyNotFoundException("Project owner not found.");

        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? "",
            DueDateUtc = request.DueDateUtc,
            OwnerId = ownerId
        };

        db.Projects.Add(project);
        await db.SaveChangesAsync();

        return await GetProjectByIdAsync(project.Id);
    }

    public async Task<ProjectDto> UpdateProjectAsync(
        int id,
        UpdateProjectRequest request)
    {
        var project = await db.Projects
            .Include(p => p.Owner)
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
            throw new KeyNotFoundException("Project not found.");

        project.Name = request.Name.Trim();
        project.Description = request.Description?.Trim() ?? "";
        project.DueDateUtc = request.DueDateUtc;

        await db.SaveChangesAsync();

        return MapProject(project);
    }

    public async Task DeleteProjectAsync(int id)
    {
        var project = await db.Projects.FindAsync(id);

        if (project is null)
            throw new KeyNotFoundException("Project not found.");

        db.Projects.Remove(project);
        await db.SaveChangesAsync();
    }

    private async Task<ProjectDto> GetProjectByIdAsync(int id)
    {
        var project = await db.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
            throw new KeyNotFoundException("Project not found.");

        return MapProject(project);
    }

    private static ProjectDto MapProject(Project project)
    {
        return new ProjectDto(
            project.Id,
            project.Name,
            project.Description,
            project.CreatedAtUtc,
            project.DueDateUtc,
            project.OwnerId,
            project.Owner?.FullName ?? "",
            project.Tasks.Count);
    }

    // =========================================================
    // TASKS - EXISTING
    // =========================================================

    public async Task<IReadOnlyList<TaskDto>> GetTasksAsync()
    {
        var tasks = await db.Tasks
            .AsNoTracking()
            .Include(t => t.Assignee)
            .Include(t => t.ReviewedBy)
            .Where(t => !t.IsDeleted && !t.IsArchived)
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync();

        return tasks.Select(MapTask).ToList();
    }

    public async Task<TaskDto> CreateTaskAsync(
        CreateTaskRequest request)
    {
        var projectExists = await db.Projects
            .AnyAsync(p => p.Id == request.ProjectId);

        if (!projectExists)
            throw new KeyNotFoundException("Project not found.");

        if (!string.IsNullOrWhiteSpace(request.AssigneeId))
        {
            var assigneeExists = await users.Users
                .AnyAsync(u => u.Id == request.AssigneeId);

            if (!assigneeExists)
                throw new KeyNotFoundException("Assignee not found.");
        }

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim() ?? "",
            Priority = request.Priority,
            Status = WorkItemStatus.Todo,
            ProjectId = request.ProjectId,
            AssigneeId = request.AssigneeId,
            DueDateUtc = request.DueDateUtc
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        return await GetTaskByIdAsync(task.Id);
    }

    public async Task<TaskDto> UpdateTaskAsync(
        int id,
        UpdateTaskRequest request)
    {
        var task = await db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        if (task.IsDeleted)
            throw new InvalidOperationException(
                "A task in trash cannot be edited.");

        if (!string.IsNullOrWhiteSpace(request.AssigneeId))
        {
            var assigneeExists = await users.Users
                .AnyAsync(u => u.Id == request.AssigneeId);

            if (!assigneeExists)
                throw new KeyNotFoundException("Assignee not found.");
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim() ?? "";
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.AssigneeId = request.AssigneeId;
        task.DueDateUtc = request.DueDateUtc;

        await db.SaveChangesAsync();

        return await GetTaskByIdAsync(id);
    }

    // Legacy method. The new API should use MoveTaskToTrashAsync.
    public async Task DeleteTaskAsync(int id)
    {
        var task = await db.Tasks.FindAsync(id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
    }

    private async Task<TaskDto> GetTaskByIdAsync(int id)
    {
        var task = await db.Tasks
            .AsNoTracking()
            .Include(t => t.Assignee)
            .Include(t => t.ReviewedBy)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        return MapTask(task);
    }

    private static TaskDto MapTask(TaskItem task)
    {
        return new TaskDto(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.ProjectId,
            task.AssigneeId,
            task.Assignee?.FullName,
            task.DueDateUtc,
            task.CreatedAtUtc,
            task.IsArchived,
            task.IsDeleted,
            task.ReviewedById,
            task.ReviewedBy?.FullName,
            task.SubmittedForReviewAtUtc,
            task.ReviewedAtUtc,
            task.ReviewComment,
            task.CompletedAtUtc);
    }

    // =========================================================
    // TASK BOARD
    // =========================================================

    public async Task<IReadOnlyList<TaskDto>> GetTaskBoardAsync(
        string userId,
        bool isManager,
        TaskBoardFilter filter)
    {
        var query = db.Tasks
            .AsNoTracking()
            .Include(t => t.Assignee)
            .Include(t => t.ReviewedBy)
            .AsQueryable();

        if (!isManager)
            query = query.Where(t => t.AssigneeId == userId);

        query = filter.IncludeDeleted
            ? query.Where(t => t.IsDeleted)
            : query.Where(t => !t.IsDeleted);

        query = filter.IncludeArchived
            ? query.Where(t => t.IsArchived)
            : query.Where(t => !t.IsArchived);

        if (filter.ProjectId.HasValue)
            query = query.Where(t => t.ProjectId == filter.ProjectId.Value);

        if (!string.IsNullOrWhiteSpace(filter.AssigneeId))
            query = query.Where(t => t.AssigneeId == filter.AssigneeId);

        if (filter.Priority.HasValue)
            query = query.Where(t => t.Priority == filter.Priority.Value);

        var tasks = await query
            .OrderBy(t => t.Status)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDateUtc)
            .ThenByDescending(t => t.CreatedAtUtc)
            .ToListAsync();

        return tasks.Select(MapTask).ToList();
    }

    // =========================================================
    // TASK DETAILS
    // =========================================================

    public async Task<TaskDetailsDto> GetTaskDetailsAsync(
        int id,
        string userId,
        bool isManager)
    {
        var task = await db.Tasks
            .AsNoTracking()
            .Include(t => t.Assignee)
            .Include(t => t.ReviewedBy)
            .Include(t => t.Comments)
                .ThenInclude(c => c.Author)
            .Include(t => t.Activities)
                .ThenInclude(a => a.Actor)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        if (!isManager && task.AssigneeId != userId)
            throw new UnauthorizedAccessException(
                "You cannot access this task.");

        var comments = task.Comments
            .OrderBy(c => c.CreatedAtUtc)
            .Select(c => new TaskCommentDto(
                c.Id,
                c.TaskId,
                c.AuthorId,
                c.Author?.FullName ?? "",
                c.Content,
                c.CreatedAtUtc,
                null))
            .ToList();

        var activities = task.Activities
            .OrderByDescending(a => a.CreatedAtUtc)
            .Select(a => new TaskActivityDto(
                a.Id,
                a.TaskId,
                a.ActorId,
                a.Actor?.FullName ?? "",
                a.Type,
                a.Description,
                a.CreatedAtUtc))
            .ToList();

        return new TaskDetailsDto(
            MapTask(task),
            comments,
            activities);
    }

    // =========================================================
    // TASK ASSIGNMENT
    // =========================================================

    public async Task<TaskDto> AssignTaskAsync(
        int id,
        AssignTaskRequest request,
        string actorId)
    {
        var task = await GetActiveTaskAsync(id);

        if (!string.IsNullOrWhiteSpace(request.AssigneeId))
        {
            var assignee = await users.FindByIdAsync(request.AssigneeId);

            if (assignee is null)
                throw new KeyNotFoundException("Assignee not found.");

            task.AssigneeId = assignee.Id;

            await AddActivityAsync(
                task.Id,
                actorId,
                TaskActivityType.Assigned,
                $"Task assigned to {assignee.FullName}.");

            await AddNotificationAsync(
                assignee.Id,
                "New task assigned",
                $"You have been assigned the task: {task.Title}");
        }
        else
        {
            task.AssigneeId = null;

            await AddActivityAsync(
                task.Id,
                actorId,
                TaskActivityType.Assigned,
                "Task assignment was removed.");
        }

        await db.SaveChangesAsync();

        return await GetTaskByIdAsync(id);
    }

    // =========================================================
    // TASK STATUS
    // =========================================================

    public async Task<TaskDto> ChangeTaskStatusAsync(
        int id,
        ChangeTaskStatusRequest request,
        string userId)
    {
        var task = await GetActiveTaskAsync(id);

        if (task.AssigneeId != userId)
            throw new UnauthorizedAccessException(
                "Only the assigned user can change this task status.");

        if (request.Status is not WorkItemStatus.Todo
            and not WorkItemStatus.InProgress)
        {
            throw new InvalidOperationException(
                "You can only move a task to To do or In progress. " +
                "Submit it for review when ready.");
        }

        if (task.Status is WorkItemStatus.InReview or WorkItemStatus.Done)
            throw new InvalidOperationException(
                "This task cannot be changed in its current status.");

        var oldStatus = task.Status;

        if (oldStatus == request.Status)
            return await GetTaskByIdAsync(id);

        task.Status = request.Status;

        await AddActivityAsync(
            task.Id,
            userId,
            TaskActivityType.StatusChanged,
            $"Status changed from {oldStatus} to {request.Status}.");

        await db.SaveChangesAsync();

        return await GetTaskByIdAsync(id);
    }

    // =========================================================
    // SUBMIT TASK FOR REVIEW
    // =========================================================

    public async Task<TaskDto> SubmitTaskForReviewAsync(
        int id,
        SubmitTaskForReviewRequest request,
        string userId)
    {
        var task = await GetActiveTaskAsync(id);

        if (task.AssigneeId != userId)
            throw new UnauthorizedAccessException(
                "Only the assigned user can submit this task for review.");

        if (task.Status is not WorkItemStatus.InProgress
            and not WorkItemStatus.ChangesRequested)
        {
            throw new InvalidOperationException(
                "Only In Progress or Changes Requested tasks can be submitted.");
        }

        task.Status = WorkItemStatus.InReview;
        task.SubmittedForReviewAtUtc = DateTime.UtcNow;
        task.ReviewComment = request.Comment?.Trim();
        task.ReviewedById = null;
        task.ReviewedAtUtc = null;

        await AddActivityAsync(
            task.Id,
            userId,
            TaskActivityType.SubmittedForReview,
            "Task submitted for review.");

        await NotifyProjectOwnerAsync(
            task,
            "Task submitted for review",
            $"The task \"{task.Title}\" is ready for review.");

        await db.SaveChangesAsync();

        return await GetTaskByIdAsync(id);
    }

    // =========================================================
    // TASK REVIEW
    // =========================================================

    public async Task<TaskDto> ReviewTaskAsync(
        int id,
        ReviewTaskRequest request,
        string reviewerId)
    {
        var task = await GetActiveTaskAsync(id);

        if (task.Status != WorkItemStatus.InReview)
            throw new InvalidOperationException(
                "Only tasks waiting for review can be reviewed.");

        var reviewer = await users.FindByIdAsync(reviewerId);

        if (reviewer is null)
            throw new KeyNotFoundException("Reviewer not found.");

        task.ReviewedById = reviewerId;
        task.ReviewedAtUtc = DateTime.UtcNow;
        task.ReviewComment = request.Comment?.Trim();

        if (request.Approved)
        {
            task.Status = WorkItemStatus.Done;
            task.CompletedAtUtc = DateTime.UtcNow;
            task.IsArchived = true;
            task.ArchivedAtUtc = DateTime.UtcNow;

            await AddActivityAsync(
                task.Id,
                reviewerId,
                TaskActivityType.ReviewApproved,
                "Task approved.");

            await AddActivityAsync(
                task.Id,
                reviewerId,
                TaskActivityType.Archived,
                "Task moved to completed archive.");
        }
        else
        {
            task.Status = WorkItemStatus.ChangesRequested;

            await AddActivityAsync(
                task.Id,
                reviewerId,
                TaskActivityType.ChangesRequested,
                string.IsNullOrWhiteSpace(request.Comment)
                    ? "Changes requested."
                    : $"Changes requested: {request.Comment.Trim()}");
        }

        if (!string.IsNullOrWhiteSpace(task.AssigneeId))
        {
            await AddNotificationAsync(
                task.AssigneeId,
                request.Approved ? "Task approved" : "Changes requested",
                request.Approved
                    ? $"Your task \"{task.Title}\" has been approved."
                    : $"Changes were requested for \"{task.Title}\".");
        }

        await db.SaveChangesAsync();

        return await GetTaskByIdAsync(id);
    }

    // =========================================================
    // TASK TRASH
    // =========================================================

    public async Task MoveTaskToTrashAsync(
        int id,
        string actorId)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        if (task.IsDeleted)
            return;

        task.IsDeleted = true;
        task.DeletedAtUtc = DateTime.UtcNow;
        task.DeletedById = actorId;

        await AddActivityAsync(
            task.Id,
            actorId,
            TaskActivityType.MovedToTrash,
            "Task moved to trash.");

        await db.SaveChangesAsync();
    }

    public async Task RestoreTaskFromTrashAsync(int id)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        if (!task.IsDeleted)
            return;

        var actorId = task.DeletedById ?? task.AssigneeId;

        task.IsDeleted = false;
        task.DeletedAtUtc = null;
        task.DeletedById = null;

        await AddActivityAsync(
            task.Id,
            actorId,
            TaskActivityType.RestoredFromTrash,
            "Task restored from trash.");

        await db.SaveChangesAsync();
    }

    public async Task PermanentlyDeleteTaskAsync(int id)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        if (!task.IsDeleted)
            throw new InvalidOperationException(
                "Only tasks in trash can be permanently deleted.");

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
    }

    // =========================================================
    // TASK ARCHIVE
    // =========================================================

    public async Task RestoreTaskFromArchiveAsync(int id)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        if (task.IsDeleted)
            throw new InvalidOperationException(
                "A task in trash cannot be restored from archive.");

        if (!task.IsArchived)
            return;

        task.IsArchived = false;
        task.ArchivedAtUtc = null;
        task.Status = WorkItemStatus.InProgress;

        await AddActivityAsync(
            task.Id,
            task.AssigneeId,
            TaskActivityType.RestoredFromArchive,
            "Task restored from completed archive.");

        await db.SaveChangesAsync();
    }

    // =========================================================
    // TASK COMMENTS
    // =========================================================

    public async Task<TaskCommentDto> AddTaskCommentAsync(
        int taskId,
        AddTaskCommentRequest request,
        string authorId)
    {
        var task = await GetActiveTaskAsync(taskId);

        var author = await users.FindByIdAsync(authorId);

        if (author is null)
            throw new KeyNotFoundException("Comment author not found.");

        var content = request.Content.Trim();

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Comment cannot be empty.");

        var comment = new TaskComment
        {
            TaskId = taskId,
            AuthorId = authorId,
            Content = content,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.TaskComments.Add(comment);

        await AddActivityAsync(
            taskId,
            authorId,
            TaskActivityType.CommentAdded,
            "A comment was added.");

        await db.SaveChangesAsync();

        return new TaskCommentDto(
            comment.Id,
            comment.TaskId,
            comment.AuthorId,
            author.FullName,
            comment.Content,
            comment.CreatedAtUtc,
            null);
    }

    // =========================================================
    // USERS
    // =========================================================

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync()
    {
        var allUsers = await users.Users
            .AsNoTracking()
            .OrderBy(u => u.FullName)
            .ToListAsync();

        var result = new List<UserDto>();

        foreach (var user in allUsers)
        {
            var userRoles = await users.GetRolesAsync(user);

            result.Add(new UserDto(
                user.Id,
                user.FullName,
                user.Email ?? "",
                userRoles.ToArray()));
        }

        return result;
    }

    // =========================================================
    // ADMIN USER MANAGEMENT
    // =========================================================

    public async Task<AdminUserDto> GetUserDetailsAsync(string userId)
    {
        var user = await users.FindByIdAsync(userId);

        if (user is null)
            throw new KeyNotFoundException("User not found.");

        return await MapAdminUserAsync(user);
    }

    private async Task<AdminUserDto> MapAdminUserAsync(AppUser user)
    {
        var userRoles = await users.GetRolesAsync(user);

        var assignedTasksCount = await db.Tasks
            .CountAsync(t => t.AssigneeId == user.Id);

        var ownedProjectsCount = await db.Projects
            .CountAsync(p => p.OwnerId == user.Id);

        var isBlocked = user.LockoutEnd.HasValue &&
                        user.LockoutEnd.Value > DateTimeOffset.UtcNow;

        return new AdminUserDto(
            user.Id,
            user.FullName,
            user.Email ?? "",
            userRoles.ToArray(),
            isBlocked,
            user.LockoutEnd,
            user.CreatedAtUtc,
            assignedTasksCount,
            ownedProjectsCount);
    }

    public async Task SetUserBlockedAsync(
        string userId,
        bool isBlocked,
        string currentAdminId)
    {
        if (userId == currentAdminId && isBlocked)
            throw new InvalidOperationException(
                "You cannot block your own account.");

        var user = await users.FindByIdAsync(userId);

        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var lockoutEnabledResult =
            await users.SetLockoutEnabledAsync(user, true);

        EnsureIdentitySucceeded(lockoutEnabledResult);

        var lockoutEnd = isBlocked
            ? DateTimeOffset.MaxValue
            : (DateTimeOffset?)null;

        var result = await users.SetLockoutEndDateAsync(user, lockoutEnd);

        EnsureIdentitySucceeded(result);
    }

    public async Task ChangeUserRoleAsync(
        string userId,
        ChangeUserRoleRequest request,
        string currentAdminId)
    {
        var allowedRoles = new[]
        {
            "Admin",
            "Moderator",
            "Customer"
        };

        var requestedRole = request.Role?.Trim();

        if (string.IsNullOrWhiteSpace(requestedRole))
            throw new ArgumentException("Role is required.");

        var newRole = allowedRoles.FirstOrDefault(
            role => role.Equals(
                requestedRole,
                StringComparison.OrdinalIgnoreCase));

        if (newRole is null)
            throw new ArgumentException("Invalid role.");

        if (!await roles.RoleExistsAsync(newRole))
            throw new InvalidOperationException(
                $"Role '{newRole}' does not exist.");

        var user = await users.FindByIdAsync(userId);

        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var currentRoles = await users.GetRolesAsync(user);

        if (currentRoles.Contains(newRole))
            return;

        var isCurrentlyAdmin = currentRoles.Contains("Admin");

        if (isCurrentlyAdmin && newRole != "Admin")
        {
            if (userId == currentAdminId)
                throw new InvalidOperationException(
                    "You cannot change your own Admin role.");

            var adminCount = await CountAdminsAsync();

            if (adminCount <= 1)
                throw new InvalidOperationException(
                    "Cannot remove the role of the last Admin.");
        }

        var addResult = await users.AddToRoleAsync(user, newRole);
        EnsureIdentitySucceeded(addResult);

        if (currentRoles.Count > 0)
        {
            var removeResult = await users.RemoveFromRolesAsync(
                user,
                currentRoles);

            EnsureIdentitySucceeded(removeResult);
        }
    }
    public async Task DeleteUserAsync(
        string userId,
        string currentAdminId)
    {
        if (userId == currentAdminId)
            throw new InvalidOperationException(
                "You cannot delete your own account.");

        var user = await users.FindByIdAsync(userId);

        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var isAdmin = await users.IsInRoleAsync(user, "Admin");

        if (isAdmin && await CountAdminsAsync() <= 1)
            throw new InvalidOperationException(
                "Cannot delete the last Admin.");

        var ownedProjectsCount = await db.Projects
            .CountAsync(p => p.OwnerId == userId);

        if (ownedProjectsCount > 0)
            throw new InvalidOperationException(
                "This user owns projects. Transfer project ownership before deleting the account.");

        var hasTaskHistory = await db.TaskActivities
            .AnyAsync(a => a.ActorId == userId);

        var hasComments = await db.TaskComments
            .AnyAsync(c => c.AuthorId == userId);

        if (hasTaskHistory || hasComments)
            throw new InvalidOperationException(
                "This user has task history or comments. The account cannot be deleted.");

        var relatedTasks = await db.Tasks
            .Where(t =>
                t.AssigneeId == userId ||
                t.ReviewedById == userId ||
                t.DeletedById == userId)
            .ToListAsync();

        foreach (var task in relatedTasks)
        {
            if (task.AssigneeId == userId)
                task.AssigneeId = null;

            if (task.ReviewedById == userId)
                task.ReviewedById = null;

            if (task.DeletedById == userId)
                task.DeletedById = null;
        }

        var notifications = await db.Notifications
            .Where(n => n.UserId == userId)
            .ToListAsync();

        db.Notifications.RemoveRange(notifications);

        await db.SaveChangesAsync();

        var result = await users.DeleteAsync(user);
        EnsureIdentitySucceeded(result);

        await db.SaveChangesAsync();
    }

    private async Task<int> CountAdminsAsync()
    {
        var allUsers = await users.Users.ToListAsync();
        var count = 0;

        foreach (var user in allUsers)
        {
            if (await users.IsInRoleAsync(user, "Admin"))
                count++;
        }

        return count;
    }

    private static void EnsureIdentitySucceeded(
        IdentityResult result)
    {
        if (result.Succeeded)
            return;

        var errors = string.Join(
            "; ",
            result.Errors.Select(e => e.Description));

        throw new InvalidOperationException(errors);
    }

    // =========================================================
    // NOTIFICATIONS
    // =========================================================

    public async Task<IReadOnlyList<NotificationDto>>
        GetNotificationsAsync(string userId)
    {
        return await db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAtUtc)
            .Take(100)
            .Select(n => new NotificationDto(
                n.Id,
                n.Title,
                n.Message,
                n.IsRead,
                n.CreatedAtUtc))
            .ToListAsync();
    }

    public async Task MarkNotificationReadAsync(
        int id,
        string userId)
    {
        var notification = await db.Notifications
            .FirstOrDefaultAsync(n =>
                n.Id == id && n.UserId == userId);

        if (notification is null)
            throw new KeyNotFoundException("Notification not found.");

        notification.IsRead = true;

        await db.SaveChangesAsync();
    }

    // =========================================================
    // CHAT
    // =========================================================

    public async Task<ChatMessageDto> SaveChatMessageAsync(
        string senderId,
        string senderName,
        string message)
    {
        var entity = new ChatMessage
        {
            SenderId = senderId,
            SenderName = senderName,
            Message = message.Trim(),
            SentAtUtc = DateTime.UtcNow
        };

        db.ChatMessages.Add(entity);

        await db.SaveChangesAsync();

        return new ChatMessageDto(
            entity.Id,
            entity.SenderId,
            entity.SenderName,
            entity.Message,
            entity.SentAtUtc);
    }

    public async Task<IReadOnlyList<ChatMessageDto>>
        GetRecentMessagesAsync()
    {
        return await db.ChatMessages
            .AsNoTracking()
            .OrderByDescending(m => m.SentAtUtc)
            .Take(50)
            .OrderBy(m => m.SentAtUtc)
            .Select(m => new ChatMessageDto(
                m.Id,
                m.SenderId,
                m.SenderName,
                m.Message,
                m.SentAtUtc))
            .ToListAsync();
    }

    // =========================================================
    // PRIVATE HELPERS
    // =========================================================

    private async Task<TaskItem> GetActiveTaskAsync(int id)
    {
        var task = await db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        if (task.IsDeleted)
            throw new InvalidOperationException("This task is in trash.");

        if (task.IsArchived)
            throw new InvalidOperationException("This task is archived.");

        return task;
    }

    private async Task AddActivityAsync(
        int taskId,
        string? actorId,
        TaskActivityType type,
        string description)
    {
        if (string.IsNullOrWhiteSpace(actorId))
            return;

        db.TaskActivities.Add(new TaskActivity
        {
            TaskId = taskId,
            ActorId = actorId,
            Type = type,
            Description = description,
            CreatedAtUtc = DateTime.UtcNow
        });

        await Task.CompletedTask;
    }

    private Task AddNotificationAsync(
        string userId,
        string title,
        string message)
    {
        db.Notifications.Add(new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            IsRead = false,
            CreatedAtUtc = DateTime.UtcNow
        });

        return Task.CompletedTask;
    }

    private async Task NotifyProjectOwnerAsync(
        TaskItem task,
        string title,
        string message)
    {
        var project = await db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == task.ProjectId);

        if (project is null)
            return;

        var owner = await users.FindByIdAsync(project.OwnerId);

        if (owner is null)
            return;

        await AddNotificationAsync(
            owner.Id,
            title,
            message);
    }
}