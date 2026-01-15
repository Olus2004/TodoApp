namespace TodoApp.Application.ViewModels;

public record UserProfileResponse(
    int UserId, 
    string Username, 
    string Email, 
    string FullName, 
    string? AvatarUrl, 
    string? Department, 
    string? Position, 
    string? Bio, 
    string? Skills, 
    string Timezone, 
    string Language,
    string? Phone,
    object? Address,
    object? SocialLinks);

public record UpdateProfileRequest(
    string? FullName,
    string? Phone,
    string? AvatarUrl,
    string? Department,
    string? Position,
    string? Bio,
    string? Skills,
    string? Timezone,
    string? Language,
    object? Address,
    object? SocialLinks);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword);

