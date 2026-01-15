using TodoApp.Application.ViewModels;

namespace TodoApp.Application.Services;

public interface INotificationService
{
    Task<IEnumerable<NotificationResponse>> GetAllNotificationsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationResponse>> GetForUserAsync(int userId, bool? unreadOnly, CancellationToken cancellationToken = default);
    Task<NotificationResponse> CreateAsync(int userId, NotificationRequest request, CancellationToken cancellationToken = default);
    Task<NotificationResponse> UpdateAsync(int notificationId, NotificationRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int notificationId, CancellationToken cancellationToken = default);
    Task MarkReadAsync(int notificationId, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default);
    Task MarkAllReadAsync(int userId, CancellationToken cancellationToken = default);
}

