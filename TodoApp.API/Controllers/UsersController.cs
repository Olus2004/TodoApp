using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Services;
using TodoApp.Application.ViewModels;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ApplicationDbContext _db;

    public UsersController(IUserService userService, ApplicationDbContext db)
    {
        _userService = userService;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _db.Users.AsNoTracking().ToListAsync();
        return Ok(users.Select(u => new
        {
            u.UserId,
            u.Username,
            u.Email,
            u.FullName,
            u.Phone,
            u.AvatarUrl,
            u.Department,
            u.Position,
            u.Status,
            u.CreatedAt,
            u.LastLogin
        }));
    }

    [HttpPost]
    public IActionResult Create([FromBody] RegisterRequest request)
    {
        // Tạo user đơn giản sử dụng lại AuthService logic đăng ký
        // Ở frontend nên dùng /auth/register, endpoint này chỉ để tương thích
        return BadRequest("Vui lòng sử dụng endpoint /api/auth/register để tạo người dùng.");
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUserProfile()
    {
        // Lấy userId từ header hoặc từ token
        // Tạm thời lấy từ header X-User-Id (frontend sẽ gửi)
        if (!Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) || 
            !int.TryParse(userIdHeader, out var userId))
        {
            return Unauthorized(new { message = "User ID not found in request" });
        }

        var profile = await _userService.GetProfileAsync(userId);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateCurrentUserProfile([FromBody] UpdateProfileRequest request)
    {
        // Lấy userId từ header
        if (!Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) || 
            !int.TryParse(userIdHeader, out var userId))
        {
            return Unauthorized(new { message = "User ID not found in request" });
        }

        var profile = await _userService.UpdateProfileAsync(userId, request);
        return Ok(profile);
    }

    [HttpPost("me/avatar")]
    public async Task<IActionResult> UploadAvatar(IFormFile file)
    {
        // Lấy userId từ header
        if (!Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) || 
            !int.TryParse(userIdHeader, out var userId))
        {
            return Unauthorized(new { message = "User ID not found in request" });
        }

        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded" });
        }

        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = "Invalid file type. Allowed: jpg, jpeg, png, gif, webp" });
        }

        // Validate file size (max 5MB)
        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest(new { message = "File size exceeds 5MB limit" });
        }

        // Save file
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var fileName = $"{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);
        
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var avatarUrl = $"/uploads/avatars/{fileName}";

        // Update user avatar
        var user = await _db.Users.FindAsync(userId);
        if (user != null)
        {
            user.AvatarUrl = avatarUrl;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        return Ok(new { avatarUrl });
    }

    [HttpPost("me/change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] TodoApp.Application.ViewModels.ChangePasswordRequest request)
    {
        // Lấy userId từ header
        if (!Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) || 
            !int.TryParse(userIdHeader, out var userId))
        {
            return Unauthorized(new { message = "User ID not found in request" });
        }

        // Validate passwords match
        if (request.NewPassword != request.ConfirmPassword)
        {
            return BadRequest(new { message = "New password and confirm password do not match" });
        }

        // Validate password length
        if (request.NewPassword.Length < 8)
        {
            return BadRequest(new { message = "New password must be at least 8 characters long" });
        }

        // Get user and verify current password
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        // Verify current password
        if (!TodoApp.Application.Services.PasswordHasher.Verify(user.PasswordHash, request.CurrentPassword))
        {
            return BadRequest(new { message = "Current password is incorrect" });
        }

        // Hash new password
        user.PasswordHash = TodoApp.Application.Services.PasswordHasher.Hash(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        
        await _db.SaveChangesAsync();

        return Ok(new { message = "Password changed successfully" });
    }

    // User Roles Management - Phải đặt trước route {userId:int} để tránh conflict
    [HttpGet("{userId:int}/roles")]
    public async Task<IActionResult> GetUserRoles(int userId)
    {
        var userRoles = await _db.UserRoles
            .Include(ur => ur.Role)
            .Where(ur => ur.UserId == userId)
            .Select(ur => new
            {
                ur.UserRoleId,
                ur.UserId,
                ur.RoleId,
                ur.AssignedBy,
                ur.AssignedAt,
                Role = ur.Role != null ? new
                {
                    ur.Role.RoleId,
                    ur.Role.RoleName,
                    ur.Role.Description,
                    ur.Role.IsSystemRole,
                    ur.Role.CreatedAt
                } : null
            })
            .ToListAsync();

        return Ok(userRoles);
    }

    [HttpPost("{userId:int}/roles")]
    public async Task<IActionResult> AssignRoleToUser(int userId, [FromBody] AssignRoleRequest request)
    {
        // Lấy userId của người gán (từ header)
        int? assignedBy = null;
        if (Request.Headers.TryGetValue("X-User-Id", out var assignedByHeader) && 
            int.TryParse(assignedByHeader, out var assignedById))
        {
            assignedBy = assignedById;
        }

        // Kiểm tra user tồn tại
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        // Kiểm tra role tồn tại
        var role = await _db.Roles.FindAsync(request.RoleId);
        if (role == null)
        {
            return NotFound(new { message = "Role not found" });
        }

        // Kiểm tra user đã có role này chưa
        var existingUserRole = await _db.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == request.RoleId);

        if (existingUserRole != null)
        {
            return BadRequest(new { message = "User already has this role" });
        }

        // Tạo user role mới
        var userRole = new TodoApp.Core.Models.UserRole
        {
            UserId = userId,
            RoleId = request.RoleId,
            AssignedBy = assignedBy,
            AssignedAt = DateTime.UtcNow
        };

        _db.UserRoles.Add(userRole);
        await _db.SaveChangesAsync();

        // Load lại với role
        await _db.Entry(userRole).Reference(ur => ur.Role).LoadAsync();

        return Ok(new
        {
            userRole.UserRoleId,
            userRole.UserId,
            userRole.RoleId,
            userRole.AssignedBy,
            userRole.AssignedAt,
            Role = new
            {
                userRole.Role!.RoleId,
                userRole.Role.RoleName,
                userRole.Role.Description,
                userRole.Role.IsSystemRole,
                userRole.Role.CreatedAt
            }
        });
    }

    [HttpDelete("{userId:int}/roles/{roleId:int}")]
    public async Task<IActionResult> RemoveRoleFromUser(int userId, int roleId)
    {
        var userRole = await _db.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

        if (userRole == null)
        {
            return NotFound(new { message = "User role not found" });
        }

        _db.UserRoles.Remove(userRole);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{userId:int}/permissions")]
    public async Task<IActionResult> GetUserPermissions(int userId)
    {
        var permissions = await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role!.RolePermissions)
            .Select(rp => rp.Permission)
            .Distinct()
            .Select(p => new
            {
                p!.PermissionId,
                p.PermissionName,
                p.Resource,
                p.Action,
                p.Description,
                p.CreatedAt
            })
            .ToListAsync();

        return Ok(permissions);
    }

    [HttpGet("{userId:int}")]
    public async Task<IActionResult> GetProfile(int userId)
    {
        var profile = await _userService.GetProfileAsync(userId);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPut("{userId:int}/profile")]
    public async Task<IActionResult> UpdateProfile(int userId, [FromBody] UpdateProfileRequest request)
    {
        var profile = await _userService.UpdateProfileAsync(userId, request);
        return Ok(profile);
    }
}

public class AssignRoleRequest
{
    public int RoleId { get; set; }
}

