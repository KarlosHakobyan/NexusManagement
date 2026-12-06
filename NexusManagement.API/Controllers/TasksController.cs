using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusManagement.Application.DTOs;
using NexusManagement.Application.Interfaces;

namespace NexusManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TasksController(
    IManagementService service) : ControllerBase
{
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException(
            "User ID claim was not found.");

    private bool IsManager =>
        User.IsInRole("Admin") || User.IsInRole("Moderator");

    // =========================================================
    // TASK BOARD
    // GET: api/tasks
    // =========================================================

    [HttpGet]
    public async Task<IActionResult> GetBoard(
        [FromQuery] int? projectId,
        [FromQuery] string? assigneeId,
        [FromQuery] Domain.Entities.TaskPriority? priority,
        [FromQuery] bool includeArchived = false,
        [FromQuery] bool includeDeleted = false)
    {
        // Only Admin can view deleted tasks.
        if (includeDeleted && !User.IsInRole("Admin"))
            return Forbid();

        // Only managers can see archived tasks.
        if (includeArchived && !IsManager)
            return Forbid();

        var filter = new TaskBoardFilter(
            projectId,
            assigneeId,
            priority,
            includeArchived,
            includeDeleted);

        var tasks = await service.GetTaskBoardAsync(
            CurrentUserId,
            IsManager,
            filter);

        return Ok(tasks);
    }

    // =========================================================
    // TASK DETAILS
    // GET: api/tasks/{id}
    // =========================================================

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDetails(int id)
    {
        var details = await service.GetTaskDetailsAsync(
            id,
            CurrentUserId,
            IsManager);

        return Ok(details);
    }

    // =========================================================
    // CREATE TASK
    // POST: api/tasks
    // =========================================================

    [HttpPost]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> Create(
        [FromBody] CreateTaskRequest request)
    {
        var task = await service.CreateTaskAsync(request);

        return CreatedAtAction(
            nameof(GetDetails),
            new { id = task.Id },
            task);
    }

    // =========================================================
    // UPDATE TASK
    // PUT: api/tasks/{id}
    // =========================================================

    [HttpPut("{id:int}")]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateTaskRequest request)
    {
        var task = await service.UpdateTaskAsync(id, request);

        return Ok(task);
    }

    // =========================================================
    // ASSIGN TASK
    // PATCH: api/tasks/{id}/assign
    // =========================================================

    [HttpPatch("{id:int}/assign")]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> Assign(
        int id,
        [FromBody] AssignTaskRequest request)
    {
        var task = await service.AssignTaskAsync(
            id,
            request,
            CurrentUserId);

        return Ok(task);
    }

    // =========================================================
    // CHANGE STATUS
    // PATCH: api/tasks/{id}/status
    // =========================================================

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(
        int id,
        [FromBody] ChangeTaskStatusRequest request)
    {
        var task = await service.ChangeTaskStatusAsync(
            id,
            request,
            CurrentUserId);

        return Ok(task);
    }

    // =========================================================
    // SUBMIT FOR REVIEW
    // POST: api/tasks/{id}/submit-review
    // =========================================================

    [HttpPost("{id:int}/submit-review")]
    public async Task<IActionResult> SubmitForReview(
        int id,
        [FromBody] SubmitTaskForReviewRequest request)
    {
        var task = await service.SubmitTaskForReviewAsync(
            id,
            request,
            CurrentUserId);

        return Ok(task);
    }

    // =========================================================
    // REVIEW TASK
    // POST: api/tasks/{id}/review
    // =========================================================

    [HttpPost("{id:int}/review")]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> Review(
        int id,
        [FromBody] ReviewTaskRequest request)
    {
        var task = await service.ReviewTaskAsync(
            id,
            request,
            CurrentUserId);

        return Ok(task);
    }

    // =========================================================
    // MOVE TO TRASH
    // DELETE: api/tasks/{id}
    // =========================================================

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> MoveToTrash(int id)
    {
        await service.MoveTaskToTrashAsync(
            id,
            CurrentUserId);

        return NoContent();
    }

    // =========================================================
    // RESTORE FROM TRASH
    // POST: api/tasks/{id}/restore
    // =========================================================

    [HttpPost("{id:int}/restore")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RestoreFromTrash(int id)
    {
        await service.RestoreTaskFromTrashAsync(id);

        return NoContent();
    }

    // =========================================================
    // PERMANENT DELETE
    // DELETE: api/tasks/{id}/permanent
    // =========================================================

    [HttpDelete("{id:int}/permanent")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> PermanentlyDelete(int id)
    {
        await service.PermanentlyDeleteTaskAsync(id);

        return NoContent();
    }

    // =========================================================
    // RESTORE FROM ARCHIVE
    // POST: api/tasks/{id}/restore-archive
    // =========================================================

    [HttpPost("{id:int}/restore-archive")]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> RestoreFromArchive(int id)
    {
        await service.RestoreTaskFromArchiveAsync(id);

        return NoContent();
    }

    // =========================================================
    // ADD COMMENT
    // POST: api/tasks/{id}/comments
    // =========================================================

    [HttpPost("{id:int}/comments")]
    public async Task<IActionResult> AddComment(
        int id,
        [FromBody] AddTaskCommentRequest request)
    {
        // Check that the current user is allowed to access this task.
        await service.GetTaskDetailsAsync(
            id,
            CurrentUserId,
            IsManager);

        var comment = await service.AddTaskCommentAsync(
            id,
            request,
            CurrentUserId);

        return Ok(comment);
    }
}