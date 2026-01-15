using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Services;
using TodoApp.Application.ViewModels;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    private readonly ApplicationDbContext _db;

    public NotificationsController(INotificationService notificationService, ApplicationDbContext db)
    {
        _notificationService = notificationService;
        _db = db;
    }

    [HttpGet("user/{userId:int}/unread-count")]
    public async Task<IActionResult> GetUnreadCount(int userId)
    {
        try
        {
            var count = await _notificationService.GetUnreadCountAsync(userId);
            return Ok(count);
        }
        catch (Exception ex)
        {
            // Log error for debugging
            Console.WriteLine($"Error in GetUnreadCount for userId {userId}: {ex.Message}");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    [HttpGet("user/{userId:int}")]
    public async Task<IActionResult> GetByUser(int userId, [FromQuery] bool? unreadOnly)
    {
        try
        {
            var result = await _notificationService.GetForUserAsync(userId, unreadOnly);
            return Ok(result);
        }
        catch (Exception ex)
        {
            // Log error for debugging
            Console.WriteLine($"Error in GetByUser for userId {userId}: {ex.Message}");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    [HttpPost("user/{userId:int}")]
    public async Task<IActionResult> Create(int userId, [FromBody] NotificationRequest request)
    {
        var created = await _notificationService.CreateAsync(userId, request);
        return Ok(created);
    }

    [HttpPut("{notificationId:int}/read")]
    public async Task<IActionResult> MarkRead(int notificationId)
    {
        await _notificationService.MarkReadAsync(notificationId);
        return NoContent();
    }

    [HttpPut("user/{userId:int}/read-all")]
    public async Task<IActionResult> MarkAllRead(int userId)
    {
        await _notificationService.MarkAllReadAsync(userId);
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notifications = await (from notif in _db.Notifications
                                  join user in _db.Users on notif.UserId equals user.UserId
                                  orderby notif.CreatedAt descending
                                  select new
                                  {
                                      notif.NotificationId,
                                      notif.UserId,
                                      UserName = user.Username,
                                      UserFullName = user.FullName,
                                      notif.Title,
                                      notif.Content,
                                      notif.NotificationType,
                                      notif.ReferenceType,
                                      notif.ReferenceId,
                                      notif.Priority,
                                      notif.IsRead,
                                      notif.ReadAt,
                                      notif.CreatedAt
                                  })
                                  .ToListAsync();

        return Ok(notifications);
    }

    [HttpPut("{notificationId:int}")]
    public async Task<IActionResult> Update(int notificationId, [FromBody] NotificationRequest request)
    {
        var updated = await _notificationService.UpdateAsync(notificationId, request);
        return Ok(updated);
    }

    [HttpDelete("{notificationId:int}")]
    public async Task<IActionResult> Delete(int notificationId)
    {
        await _notificationService.DeleteAsync(notificationId);
        return NoContent();
    }
}

