using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusManagement.Application.DTOs;
using NexusManagement.Application.Interfaces;

namespace NexusManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProjectsController(IManagementService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await service.GetProjectsAsync());
    }

    [HttpPost]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> Create(
        [FromBody] CreateProjectRequest request)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(ownerId))
            return Unauthorized();

        var project = await service.CreateProjectAsync(request, ownerId);

        return CreatedAtAction(nameof(Get), new { id = project.Id }, project);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "ManagementAccess")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateProjectRequest request)
    {
        var project = await service.UpdateProjectAsync(id, request);
        return Ok(project);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteProjectAsync(id);
        return NoContent();
    }
}