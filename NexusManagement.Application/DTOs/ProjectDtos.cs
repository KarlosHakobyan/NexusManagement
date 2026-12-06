namespace NexusManagement.Application.DTOs;

public record ProjectDto(
    int Id,
    string Name,
    string Description,
    DateTime CreatedAtUtc,
    DateTime? DueDateUtc,
    string OwnerId,
    string OwnerName,
    int TaskCount);

public record CreateProjectRequest(
    string Name,
    string Description,
    DateTime? DueDateUtc);

public record UpdateProjectRequest(
    string Name,
    string Description,
    DateTime? DueDateUtc);