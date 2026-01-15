using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PermissionsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public PermissionsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/permissions
    [HttpGet]
    public async Task<IActionResult> GetAllPermissions()
    {
        var permissions = await _db.Permissions
            .AsNoTracking()
            .Select(p => new
            {
                p.PermissionId,
                p.PermissionName,
                p.Resource,
                p.Action,
                p.Description,
                p.CreatedAt
            })
            .ToListAsync();

        return Ok(permissions);
    }

    // GET: api/permissions/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPermission(int id)
    {
        var permission = await _db.Permissions
            .AsNoTracking()
            .Where(p => p.PermissionId == id)
            .Select(p => new
            {
                p.PermissionId,
                p.PermissionName,
                p.Resource,
                p.Action,
                p.Description,
                p.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (permission == null)
        {
            return NotFound(new { message = "Permission not found" });
        }

        return Ok(permission);
    }

    // POST: api/permissions
    [HttpPost]
    public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionRequest request)
    {
        // Kiểm tra permission name đã tồn tại chưa
        var existingPermission = await _db.Permissions
            .FirstOrDefaultAsync(p => p.PermissionName == request.PermissionName);

        if (existingPermission != null)
        {
            return BadRequest(new { message = "Permission name already exists" });
        }

        var permission = new TodoApp.Core.Models.Permission
        {
            PermissionName = request.PermissionName,
            Resource = request.Resource,
            Action = request.Action,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };

        _db.Permissions.Add(permission);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPermission), new { id = permission.PermissionId }, new
        {
            permission.PermissionId,
            permission.PermissionName,
            permission.Resource,
            permission.Action,
            permission.Description,
            permission.CreatedAt
        });
    }

    // PUT: api/permissions/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePermission(int id, [FromBody] UpdatePermissionRequest request)
    {
        var permission = await _db.Permissions.FindAsync(id);
        if (permission == null)
        {
            return NotFound(new { message = "Permission not found" });
        }

        // Kiểm tra permission name đã tồn tại chưa (nếu thay đổi)
        if (!string.IsNullOrEmpty(request.PermissionName) && request.PermissionName != permission.PermissionName)
        {
            var existingPermission = await _db.Permissions
                .FirstOrDefaultAsync(p => p.PermissionName == request.PermissionName && p.PermissionId != id);

            if (existingPermission != null)
            {
                return BadRequest(new { message = "Permission name already exists" });
            }

            permission.PermissionName = request.PermissionName;
        }

        if (!string.IsNullOrEmpty(request.Resource))
        {
            permission.Resource = request.Resource;
        }

        if (!string.IsNullOrEmpty(request.Action))
        {
            permission.Action = request.Action;
        }

        if (request.Description != null)
        {
            permission.Description = request.Description;
        }

        await _db.SaveChangesAsync();

        return Ok(new
        {
            permission.PermissionId,
            permission.PermissionName,
            permission.Resource,
            permission.Action,
            permission.Description,
            permission.CreatedAt
        });
    }

    // DELETE: api/permissions/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePermission(int id)
    {
        var permission = await _db.Permissions.FindAsync(id);
        if (permission == null)
        {
            return NotFound(new { message = "Permission not found" });
        }

        _db.Permissions.Remove(permission);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

public class CreatePermissionRequest
{
    public string PermissionName { get; set; } = null!;
    public string? Resource { get; set; }
    public string? Action { get; set; }
    public string? Description { get; set; }
}

public class UpdatePermissionRequest
{
    public string? PermissionName { get; set; }
    public string? Resource { get; set; }
    public string? Action { get; set; }
    public string? Description { get; set; }
}


