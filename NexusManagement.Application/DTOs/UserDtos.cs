namespace NexusManagement.Application.DTOs;

public record UserDto(
    string Id,
    string FullName,
    string Email,
    string[] Roles);

public record AdminUserDto(
    string Id,
    string FullName,
    string Email,
    string[] Roles,
    bool IsBlocked,
    DateTimeOffset? LockoutEnd,
    DateTime CreatedAtUtc,
    int AssignedTasksCount,
    int OwnedProjectsCount);

public record BlockUserRequest(
    bool IsBlocked);

public record ChangeUserRoleRequest(
    string Role);