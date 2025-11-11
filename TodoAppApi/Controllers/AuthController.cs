using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using TodoApp.Db;
using TodoApp.Db.Models;
using TodoApp.Services;
using TodoApp.ViewModels;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TodoAppContext _context;
        private readonly IJwtService _jwtService;

        public AuthController(TodoAppContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
        {
            // Kiểm tra username đã tồn tại
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return BadRequest(new { message = "Username đã tồn tại" });
            }

            // Kiểm tra email đã tồn tại
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "Email đã tồn tại" });
            }

            // Hash password
            var passwordHash = HashPassword(request.Password);

            // Tạo user mới
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                FullName = request.FullName,
                PasswordHash = passwordHash,
                Phone = request.Phone,
                Status = 1,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Tạo token
            var token = _jwtService.GenerateToken(user.UserId, user.Username, user.Email);

            return Ok(new AuthResponse
            {
                Token = token,
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Username hoặc password không đúng" });
            }

            if (user.Status != 1)
            {
                return Unauthorized(new { message = "Tài khoản đã bị khóa" });
            }

            // Cập nhật last login
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Tạo token
            var token = _jwtService.GenerateToken(user.UserId, user.Username, user.Email);

            return Ok(new AuthResponse
            {
                Token = token,
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName
            });
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string passwordHash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == passwordHash;
        }
    }
}

