using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using NexusManagement.Application.Interfaces;

namespace NexusManagement.API.Hubs;

[Authorize]
public class ChatHub(IManagementService service) : Hub
{
    public async Task SendMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message) || message.Length > 2000)
        {
            throw new HubException(
                "Message must contain 1–2000 characters.");
        }

        var userId = Context.User?
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            throw new HubException("Unauthorized.");

        var senderName = Context.User?.Identity?.Name ?? "User";

        var savedMessage = await service.SaveChatMessageAsync(
            userId,
            senderName,
            message.Trim());

        await Clients.All.SendAsync(
            "ReceiveMessage",
            savedMessage);
    }
}