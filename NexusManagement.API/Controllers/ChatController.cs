using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusManagement.Application.Interfaces;

namespace NexusManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/chat")]
public class ChatController(IManagementService service) : ControllerBase
{
    [HttpGet("recent")]
    public async Task<IActionResult> Recent()
    {
        return Ok(await service.GetRecentMessagesAsync());
    }
}