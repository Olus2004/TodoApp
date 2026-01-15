namespace TodoApp.Application.ViewModels;

public record NotificationRequest(string Title, string? Content, short? NotificationType, string? ReferenceType, int? ReferenceId, short Priority);
public record NotificationResponse(
    int NotificationId,
    int UserId,
    string Title,
    string? Content,
    short? NotificationType,
    string? ReferenceType,
    int? ReferenceId,
    bool IsRead,
    DateTime? ReadAt,
    DateTime CreatedAt);

