namespace NexusManagement.Application.DTOs;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password);

public record LoginRequest(
    string Email,
    string Password);

public record AuthResponse(
    string Token,
    DateTime ExpiresAtUtc,
    string FullName,
    string Email,
    string[] Roles);