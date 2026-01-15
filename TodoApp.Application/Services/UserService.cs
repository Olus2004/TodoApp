using Microsoft.EntityFrameworkCore;
using TodoApp.Application.ViewModels;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Application.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _db;

    public UserService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<UserProfileResponse?> GetProfileAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
        var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        return Map(user, profile);
    }

    public async Task<UserProfileResponse> UpdateProfileAsync(int userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken)
                   ?? throw new InvalidOperationException("User not found.");

        user.FullName = request.FullName ?? user.FullName;
        user.Phone = request.Phone ?? user.Phone;
        user.AvatarUrl = request.AvatarUrl ?? user.AvatarUrl;
        user.Department = request.Department ?? user.Department;
        user.Position = request.Position ?? user.Position;
        user.UpdatedAt = DateTime.UtcNow;

        var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (profile is null)
        {
            profile = new UserProfile { UserId = userId };
            _db.UserProfiles.Add(profile);
        }

        profile.Bio = request.Bio ?? profile.Bio;
        profile.Skills = request.Skills ?? profile.Skills;
        profile.Timezone = request.Timezone ?? profile.Timezone;
        profile.Language = request.Language ?? profile.Language;
        
        // Xử lý Address - lưu dưới dạng JSON string
        if (request.Address != null)
        {
            profile.Address = System.Text.Json.JsonSerializer.Serialize(request.Address);
        }
        
        // UpdatedAt đã được ignore trong DbContext vì bảng user_profiles không có cột này

        await _db.SaveChangesAsync(cancellationToken);
        return Map(user, profile);
    }

    private static UserProfileResponse Map(User user, UserProfile? profile)
    {
        object? address = null;
        if (!string.IsNullOrEmpty(profile?.Address))
        {
            try
            {
                address = System.Text.Json.JsonSerializer.Deserialize<object>(profile.Address);
            }
            catch
            {
                // Ignore parse error
            }
        }

        // SocialLinks có thể được lưu trong một field khác hoặc trong Address
        // Tạm thời trả về null, sẽ cần thêm field vào UserProfile nếu cần
        object? socialLinks = null;

        return new UserProfileResponse(
            user.UserId,
            user.Username,
            user.Email,
            user.FullName,
            user.AvatarUrl,
            user.Department,
            user.Position,
            profile?.Bio,
            profile?.Skills,
            profile?.Timezone ?? "Asia/Ho_Chi_Minh",
            profile?.Language ?? "vi",
            user.Phone,
            address,
            socialLinks);
    }
}

