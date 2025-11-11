using System.Security.Claims;

namespace TodoApp.Services
{
    public interface IJwtService
    {
        string GenerateToken(int userId, string username, string email);
        ClaimsPrincipal? ValidateToken(string token);
    }
}

