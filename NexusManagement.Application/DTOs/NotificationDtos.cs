namespace NexusManagement.Application.DTOs;

public record NotificationDto(
    int Id,
    string Title,
    string Message,
    bool IsRead,
    DateTime CreatedAtUtc);

public record ChatMessageDto(
    int Id,
    string SenderId,
    string SenderName,
    string Message,
    DateTime SentAtUtc);