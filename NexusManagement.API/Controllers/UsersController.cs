using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusManagement.Application.DTOs;
using NexusManagement.Application.Interfaces;

namespace NexusManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController(
    IManagementService service) : ControllerBase
{
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException("User ID not found.");

    // GET: api/users
    // Admin and Moderator

    [HttpGet]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> Get()
    {
        var users = await service.GetUsersAsync();

        return Ok(users);
    }

    // GET: api/users/{id}
    // Admin only

    [HttpGet("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetDetails(string id)
    {
        var user = await service.GetUserDetailsAsync(id);

        return Ok(user);
    }

    // PATCH: api/users/{id}/block
    // Admin only

    [HttpPatch("{id}/block")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> SetBlocked(
        string id,
        [FromBody] BlockUserRequest request)
    {
        await service.SetUserBlockedAsync(
            id,
            request.IsBlocked,
            CurrentUserId);

        return NoContent();
    }

    // PUT: api/users/{id}/role
    // Admin only

    [HttpPut("{id}/role")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ChangeRole(
        string id,
        [FromBody] ChangeUserRoleRequest request)
    {
        await service.ChangeUserRoleAsync(
            id,
            request,
            CurrentUserId);

        return NoContent();
    }

    // DELETE: api/users/{id}
    // Admin only

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(string id)
    {
        await service.DeleteUserAsync(
            id,
            CurrentUserId);

        return NoContent();
    }
}