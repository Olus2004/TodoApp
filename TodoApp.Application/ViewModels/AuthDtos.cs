namespace TodoApp.Application.ViewModels;

public record RegisterRequest(string Username, string Email, string Password, string FullName);
public record LoginRequest(string UsernameOrEmail, string Password);

// Khớp với AuthResponse ở frontend
public record TokenResponse(
    int UserId,
    string Username,
    string Email,
    string FullName,
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt);

public record RefreshRequest(string RefreshToken);

