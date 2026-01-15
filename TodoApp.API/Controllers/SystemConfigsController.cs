using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SystemConfigsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public SystemConfigsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/system-configs
    [HttpGet]
    public async Task<IActionResult> GetAllConfigs()
    {
        var configs = await _db.SystemConfigs
            .AsNoTracking()
            .Select(c => new
            {
                c.ConfigId,
                c.ConfigKey,
                c.ConfigValue,
                c.Description,
                c.DataType,
                c.IsPublic,
                c.UpdatedAt,
                c.UpdatedBy
            })
            .ToListAsync();

        return Ok(configs);
    }

    // GET: api/system-configs/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetConfig(int id)
    {
        var config = await _db.SystemConfigs
            .AsNoTracking()
            .Where(c => c.ConfigId == id)
            .Select(c => new
            {
                c.ConfigId,
                c.ConfigKey,
                c.ConfigValue,
                c.Description,
                c.DataType,
                c.IsPublic,
                c.UpdatedAt,
                c.UpdatedBy
            })
            .FirstOrDefaultAsync();

        if (config == null)
        {
            return NotFound(new { message = "Config not found" });
        }

        return Ok(config);
    }

    // GET: api/system-configs/key/{key}
    [HttpGet("key/{key}")]
    public async Task<IActionResult> GetConfigByKey(string key)
    {
        var config = await _db.SystemConfigs
            .AsNoTracking()
            .Where(c => c.ConfigKey == key)
            .Select(c => new
            {
                c.ConfigId,
                c.ConfigKey,
                c.ConfigValue,
                c.Description,
                c.DataType,
                c.IsPublic,
                c.UpdatedAt,
                c.UpdatedBy
            })
            .FirstOrDefaultAsync();

        if (config == null)
        {
            return NotFound(new { message = "Config not found" });
        }

        return Ok(config);
    }

    // POST: api/system-configs
    [HttpPost]
    public async Task<IActionResult> CreateConfig([FromBody] CreateConfigRequest request)
    {
        // Kiểm tra config key đã tồn tại chưa
        var existingConfig = await _db.SystemConfigs
            .FirstOrDefaultAsync(c => c.ConfigKey == request.ConfigKey);

        if (existingConfig != null)
        {
            return BadRequest(new { message = "Config key already exists" });
        }

        // Lấy userId của người tạo (từ header)
        int? updatedBy = null;
        if (Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) && 
            int.TryParse(userIdHeader, out var userId))
        {
            updatedBy = userId;
        }

        var config = new TodoApp.Core.Models.SystemConfig
        {
            ConfigKey = request.ConfigKey,
            ConfigValue = request.ConfigValue,
            Description = request.Description,
            DataType = request.DataType ?? "string",
            IsPublic = request.IsPublic ?? false,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = updatedBy
        };

        _db.SystemConfigs.Add(config);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetConfig), new { id = config.ConfigId }, new
        {
            config.ConfigId,
            config.ConfigKey,
            config.ConfigValue,
            config.Description,
            config.DataType,
            config.IsPublic,
            config.UpdatedAt,
            config.UpdatedBy
        });
    }

    // PUT: api/system-configs/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateConfig(int id, [FromBody] UpdateConfigRequest request)
    {
        var config = await _db.SystemConfigs.FindAsync(id);
        if (config == null)
        {
            return NotFound(new { message = "Config not found" });
        }

        // Lấy userId của người cập nhật (từ header)
        int? updatedBy = null;
        if (Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) && 
            int.TryParse(userIdHeader, out var userId))
        {
            updatedBy = userId;
        }

        if (request.ConfigValue != null)
        {
            config.ConfigValue = request.ConfigValue;
        }

        if (request.Description != null)
        {
            config.Description = request.Description;
        }

        if (!string.IsNullOrEmpty(request.DataType))
        {
            config.DataType = request.DataType;
        }

        if (request.IsPublic.HasValue)
        {
            config.IsPublic = request.IsPublic.Value;
        }

        config.UpdatedAt = DateTime.UtcNow;
        config.UpdatedBy = updatedBy;

        await _db.SaveChangesAsync();

        return Ok(new
        {
            config.ConfigId,
            config.ConfigKey,
            config.ConfigValue,
            config.Description,
            config.DataType,
            config.IsPublic,
            config.UpdatedAt,
            config.UpdatedBy
        });
    }

    // DELETE: api/system-configs/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteConfig(int id)
    {
        var config = await _db.SystemConfigs.FindAsync(id);
        if (config == null)
        {
            return NotFound(new { message = "Config not found" });
        }

        _db.SystemConfigs.Remove(config);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

public class CreateConfigRequest
{
    public string ConfigKey { get; set; } = null!;
    public string? ConfigValue { get; set; }
    public string? Description { get; set; }
    public string? DataType { get; set; }
    public bool? IsPublic { get; set; }
}

public class UpdateConfigRequest
{
    public string? ConfigValue { get; set; }
    public string? Description { get; set; }
    public string? DataType { get; set; }
    public bool? IsPublic { get; set; }
}


