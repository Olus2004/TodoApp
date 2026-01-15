using Microsoft.EntityFrameworkCore;
using TodoApp.Application.ViewModels;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Application.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;

    public AuthService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TokenResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (await _db.Users.AnyAsync(u => u.Username == request.Username || u.Email == request.Email, cancellationToken))
        {
            throw new InvalidOperationException("User already exists.");
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            FullName = request.FullName,
            PasswordHash = PasswordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
        return await IssueTokensAsync(user.UserId, cancellationToken);
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail,
            cancellationToken);
        if (user is null || !PasswordHasher.Verify(user.PasswordHash, request.Password))
        {
            throw new InvalidOperationException("Invalid credentials.");
        }

        user.LastLogin = DateTime.UtcNow;
        _db.LoginHistories.Add(new LoginHistory
        {
            UserId = user.UserId,
            LoginTime = DateTime.UtcNow,
            LoginStatus = 1
        });
        await _db.SaveChangesAsync(cancellationToken);
        return await IssueTokensAsync(user.UserId, cancellationToken);
    }

    public async Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken = default)
    {
        var token = await _db.AuthenticationTokens.FirstOrDefaultAsync(
            t => t.Token == request.RefreshToken && !t.IsRevoked && t.TokenType == 1 && t.ExpiresAt > DateTime.UtcNow,
            cancellationToken);
        if (token is null)
        {
            throw new InvalidOperationException("Invalid refresh token.");
        }

        token.IsRevoked = true;
        await _db.SaveChangesAsync(cancellationToken);
        return await IssueTokensAsync(token.UserId, cancellationToken);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var tokens = await _db.AuthenticationTokens
            .Where(t => t.Token == refreshToken)
            .ToListAsync(cancellationToken);
        foreach (var t in tokens)
        {
            t.IsRevoked = true;
        }
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<TokenResponse> IssueTokensAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await _db.Users.FirstAsync(u => u.UserId == userId, cancellationToken);
        var access = CreateTokenString();
        var refresh = CreateTokenString();
        var now = DateTime.UtcNow;

        _db.AuthenticationTokens.Add(new AuthenticationToken
        {
            UserId = userId,
            Token = access,
            TokenType = 0,
            ExpiresAt = now.AddHours(1),
            IsRevoked = false,
            CreatedAt = now
        });

        _db.AuthenticationTokens.Add(new AuthenticationToken
        {
            UserId = userId,
            Token = refresh,
            TokenType = 1,
            ExpiresAt = now.AddDays(7),
            IsRevoked = false,
            CreatedAt = now
        });

        await _db.SaveChangesAsync(cancellationToken);
        return new TokenResponse(
            user.UserId,
            user.Username,
            user.Email,
            user.FullName,
            access,
            refresh,
            now.AddHours(1));
    }

    private static string CreateTokenString() => Convert.ToBase64String(Guid.NewGuid().ToByteArray());
}

