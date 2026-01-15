using Microsoft.EntityFrameworkCore;
using TodoApp.Application.ViewModels;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Application.Services;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _db;

    public NotificationService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<NotificationResponse>> GetAllNotificationsAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.Notifications
            .AsNoTracking()
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
        
        return items.Select(n => new NotificationResponse(
            n.NotificationId,
            n.UserId,
            n.Title,
            n.Content,
            n.NotificationType,
            n.ReferenceType,
            n.ReferenceId,
            n.IsRead,
            n.ReadAt,
            n.CreatedAt));
    }

    public async Task<IEnumerable<NotificationResponse>> GetForUserAsync(int userId, bool? unreadOnly, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _db.Notifications.AsNoTracking().Where(n => n.UserId == userId);
            if (unreadOnly == true)
            {
                query = query.Where(n => !n.IsRead);
            }

            var items = await query.OrderByDescending(n => n.CreatedAt).ToListAsync(cancellationToken);
            var result = items.Select(n => new NotificationResponse(
                n.NotificationId,
                n.UserId,
                n.Title,
                n.Content,
                n.NotificationType,
                n.ReferenceType,
                n.ReferenceId,
                n.IsRead,
                n.ReadAt,
                n.CreatedAt)).ToList();
            
            return result;
        }
        catch (Exception ex)
        {
            // Log error for debugging
            Console.WriteLine($"Error in GetForUserAsync for userId {userId}: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<NotificationResponse> CreateAsync(int userId, NotificationRequest request, CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            UserId = userId,
            Title = request.Title,
            Content = request.Content,
            NotificationType = request.NotificationType,
            ReferenceType = request.ReferenceType,
            ReferenceId = request.ReferenceId,
            Priority = request.Priority,
            CreatedAt = DateTime.UtcNow
        };
        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync(cancellationToken);
        return new NotificationResponse(
            notification.NotificationId,
            notification.UserId,
            notification.Title,
            notification.Content,
            notification.NotificationType,
            notification.ReferenceType,
            notification.ReferenceId,
            notification.IsRead,
            notification.ReadAt,
            notification.CreatedAt);
    }

    public async Task MarkReadAsync(int notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId, cancellationToken);
        if (notification is null) return;
        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _db.Notifications
            .AsNoTracking()
            .CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken);
    }

    public async Task MarkAllReadAsync(int userId, CancellationToken cancellationToken = default)
    {
        var unreadNotifications = await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var notification in unreadNotifications)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<NotificationResponse> UpdateAsync(int notificationId, NotificationRequest request, CancellationToken cancellationToken = default)
    {
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId, cancellationToken);
        if (notification is null)
            throw new InvalidOperationException($"Notification with ID {notificationId} not found");

        notification.Title = request.Title;
        notification.Content = request.Content;
        notification.NotificationType = request.NotificationType;
        notification.ReferenceType = request.ReferenceType;
        notification.ReferenceId = request.ReferenceId;
        notification.Priority = request.Priority;

        await _db.SaveChangesAsync(cancellationToken);

        return new NotificationResponse(
            notification.NotificationId,
            notification.UserId,
            notification.Title,
            notification.Content,
            notification.NotificationType,
            notification.ReferenceType,
            notification.ReferenceId,
            notification.IsRead,
            notification.ReadAt,
            notification.CreatedAt);
    }

    public async Task DeleteAsync(int notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId, cancellationToken);
        if (notification is null) return;

        _db.Notifications.Remove(notification);
        await _db.SaveChangesAsync(cancellationToken);
    }
}

