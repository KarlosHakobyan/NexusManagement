using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NexusManagement.Domain.Entities;

namespace NexusManagement.API.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/role-management")]
public class RoleManagementController(
    UserManager<AppUser> users,
    RoleManager<IdentityRole> roles) : ControllerBase
{
    private static readonly string[] AllowedRoles =
    [
        "Admin",
        "Moderator",
        "Customer"
    ];

    [HttpPut("{userId}/assign")]
    public async Task<IActionResult> AssignRole(
        string userId,
        [FromQuery] string role)
    {
        if (string.IsNullOrWhiteSpace(role) ||
            !AllowedRoles.Contains(role, StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Invalid role."
            });
        }

        var normalizedRole = AllowedRoles.First(
            r => r.Equals(role, StringComparison.OrdinalIgnoreCase));

        if (!await roles.RoleExistsAsync(normalizedRole))
        {
            return BadRequest(new
            {
                message = "Role does not exist."
            });
        }

        var user = await users.FindByIdAsync(userId);

        if (user is null)
            return NotFound(new { message = "User not found." });

        var currentRoles = await users.GetRolesAsync(user);

        var removeResult = await users.RemoveFromRolesAsync(
            user,
            currentRoles);

        if (!removeResult.Succeeded)
            return BadRequest(removeResult.Errors);

        var addResult = await users.AddToRoleAsync(
            user,
            normalizedRole);

        if (!addResult.Succeeded)
        {
            // Try to restore the previous roles if assignment fails.
            if (currentRoles.Count > 0)
                await users.AddToRolesAsync(user, currentRoles);

            return BadRequest(addResult.Errors);
        }

        return NoContent();
    }
}