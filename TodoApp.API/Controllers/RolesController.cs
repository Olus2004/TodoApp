using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public RolesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/roles
    [HttpGet]
    public async Task<IActionResult> GetAllRoles()
    {
        var roles = await _db.Roles
            .AsNoTracking()
            .Select(r => new
            {
                r.RoleId,
                r.RoleName,
                r.Description,
                r.IsSystemRole,
                r.CreatedAt
            })
            .ToListAsync();

        return Ok(roles);
    }

    // GET: api/roles/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRole(int id)
    {
        var role = await _db.Roles
            .AsNoTracking()
            .Where(r => r.RoleId == id)
            .Select(r => new
            {
                r.RoleId,
                r.RoleName,
                r.Description,
                r.IsSystemRole,
                r.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (role == null)
        {
            return NotFound(new { message = "Role not found" });
        }

        return Ok(role);
    }

    // POST: api/roles
    [HttpPost]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request)
    {
        // Kiểm tra role name đã tồn tại chưa
        var existingRole = await _db.Roles
            .FirstOrDefaultAsync(r => r.RoleName == request.RoleName);

        if (existingRole != null)
        {
            return BadRequest(new { message = "Role name already exists" });
        }

        var role = new TodoApp.Core.Models.Role
        {
            RoleName = request.RoleName,
            Description = request.Description,
            IsSystemRole = request.IsSystemRole ?? false,
            CreatedAt = DateTime.UtcNow
        };

        _db.Roles.Add(role);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRole), new { id = role.RoleId }, new
        {
            role.RoleId,
            role.RoleName,
            role.Description,
            role.IsSystemRole,
            role.CreatedAt
        });
    }

    // PUT: api/roles/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleRequest request)
    {
        var role = await _db.Roles.FindAsync(id);
        if (role == null)
        {
            return NotFound(new { message = "Role not found" });
        }

        // Kiểm tra role name đã tồn tại chưa (nếu thay đổi)
        if (!string.IsNullOrEmpty(request.RoleName) && request.RoleName != role.RoleName)
        {
            var existingRole = await _db.Roles
                .FirstOrDefaultAsync(r => r.RoleName == request.RoleName && r.RoleId != id);

            if (existingRole != null)
            {
                return BadRequest(new { message = "Role name already exists" });
            }

            role.RoleName = request.RoleName;
        }

        if (!string.IsNullOrEmpty(request.Description))
        {
            role.Description = request.Description;
        }

        await _db.SaveChangesAsync();

        return Ok(new
        {
            role.RoleId,
            role.RoleName,
            role.Description,
            role.IsSystemRole,
            role.CreatedAt
        });
    }

    // DELETE: api/roles/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRole(int id)
    {
        var role = await _db.Roles.FindAsync(id);
        if (role == null)
        {
            return NotFound(new { message = "Role not found" });
        }

        // Không cho phép xóa system role
        if (role.IsSystemRole)
        {
            return BadRequest(new { message = "Cannot delete system role" });
        }

        _db.Roles.Remove(role);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // GET: api/roles/{roleId}/permissions
    [HttpGet("{roleId:int}/permissions")]
    public async Task<IActionResult> GetRolePermissions(int roleId)
    {
        var rolePermissions = await _db.RolePermissions
            .Include(rp => rp.Role)
            .Include(rp => rp.Permission)
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => new
            {
                rp.RolePermissionId,
                rp.RoleId,
                rp.PermissionId,
                rp.GrantedAt,
                Role = rp.Role != null ? new
                {
                    rp.Role.RoleId,
                    rp.Role.RoleName,
                    rp.Role.Description,
                    rp.Role.IsSystemRole,
                    rp.Role.CreatedAt
                } : null,
                Permission = rp.Permission != null ? new
                {
                    rp.Permission.PermissionId,
                    rp.Permission.PermissionName,
                    rp.Permission.Resource,
                    rp.Permission.Action,
                    rp.Permission.Description,
                    rp.Permission.CreatedAt
                } : null
            })
            .ToListAsync();

        return Ok(rolePermissions);
    }

    // POST: api/roles/{roleId}/permissions
    [HttpPost("{roleId:int}/permissions")]
    public async Task<IActionResult> GrantPermissionToRole(int roleId, [FromBody] GrantPermissionRequest request)
    {
        // Kiểm tra role tồn tại
        var role = await _db.Roles.FindAsync(roleId);
        if (role == null)
        {
            return NotFound(new { message = "Role not found" });
        }

        // Kiểm tra permission tồn tại
        var permission = await _db.Permissions.FindAsync(request.PermissionId);
        if (permission == null)
        {
            return NotFound(new { message = "Permission not found" });
        }

        // Kiểm tra đã có permission này chưa
        var existingRolePermission = await _db.RolePermissions
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == request.PermissionId);

        if (existingRolePermission != null)
        {
            return BadRequest(new { message = "Role already has this permission" });
        }

        var rolePermission = new TodoApp.Core.Models.RolePermission
        {
            RoleId = roleId,
            PermissionId = request.PermissionId,
            GrantedAt = DateTime.UtcNow
        };

        _db.RolePermissions.Add(rolePermission);
        await _db.SaveChangesAsync();

        // Load lại với relations
        await _db.Entry(rolePermission).Reference(rp => rp.Role).LoadAsync();
        await _db.Entry(rolePermission).Reference(rp => rp.Permission).LoadAsync();

        return Ok(new
        {
            rolePermission.RolePermissionId,
            rolePermission.RoleId,
            rolePermission.PermissionId,
            rolePermission.GrantedAt,
            Role = new
            {
                rolePermission.Role!.RoleId,
                rolePermission.Role.RoleName,
                rolePermission.Role.Description,
                rolePermission.Role.IsSystemRole,
                rolePermission.Role.CreatedAt
            },
            Permission = new
            {
                rolePermission.Permission!.PermissionId,
                rolePermission.Permission.PermissionName,
                rolePermission.Permission.Resource,
                rolePermission.Permission.Action,
                rolePermission.Permission.Description,
                rolePermission.Permission.CreatedAt
            }
        });
    }

    // DELETE: api/roles/{roleId}/permissions/{permissionId}
    [HttpDelete("{roleId:int}/permissions/{permissionId:int}")]
    public async Task<IActionResult> RevokePermissionFromRole(int roleId, int permissionId)
    {
        var rolePermission = await _db.RolePermissions
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);

        if (rolePermission == null)
        {
            return NotFound(new { message = "Role permission not found" });
        }

        _db.RolePermissions.Remove(rolePermission);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

public class CreateRoleRequest
{
    public string RoleName { get; set; } = null!;
    public string? Description { get; set; }
    public bool? IsSystemRole { get; set; }
}

public class UpdateRoleRequest
{
    public string? RoleName { get; set; }
    public string? Description { get; set; }
}

public class GrantPermissionRequest
{
    public int PermissionId { get; set; }
}


