using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AuditLogsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/audit-logs
    [HttpGet]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] int? userId,
        [FromQuery] string? actionType,
        [FromQuery] string? tableName,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = _db.AuditLogs.AsNoTracking().AsQueryable();

        // Filters
        if (userId.HasValue)
        {
            query = query.Where(log => log.UserId == userId.Value);
        }

        if (!string.IsNullOrEmpty(actionType))
        {
            query = query.Where(log => log.ActionType == actionType);
        }

        if (!string.IsNullOrEmpty(tableName))
        {
            query = query.Where(log => log.TableName == tableName);
        }

        if (startDate.HasValue)
        {
            query = query.Where(log => log.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(log => log.CreatedAt <= endDate.Value);
        }

        // Get total count
        var total = await query.CountAsync();

        // Pagination
        var logs = await query
            .OrderByDescending(log => log.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(log => new
            {
                log.LogId,
                log.UserId,
                log.ActionType,
                log.TableName,
                log.RecordId,
                log.OldValue,
                log.NewValue,
                log.IpAddress,
                log.UserAgent,
                log.CreatedAt,
                UserName = log.UserId.HasValue
                    ? _db.Users.Where(u => u.UserId == log.UserId.Value).Select(u => u.FullName).FirstOrDefault()
                    : null
            })
            .ToListAsync();

        return Ok(new
        {
            logs,
            total,
            page,
            pageSize
        });
    }

    // GET: api/audit-logs/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAuditLog(int id)
    {
        var log = await _db.AuditLogs
            .AsNoTracking()
            .Where(l => l.LogId == id)
            .Select(log => new
            {
                log.LogId,
                log.UserId,
                log.ActionType,
                log.TableName,
                log.RecordId,
                log.OldValue,
                log.NewValue,
                log.IpAddress,
                log.UserAgent,
                log.CreatedAt,
                UserName = log.UserId.HasValue
                    ? _db.Users.Where(u => u.UserId == log.UserId.Value).Select(u => u.FullName).FirstOrDefault()
                    : null
            })
            .FirstOrDefaultAsync();

        if (log == null)
        {
            return NotFound(new { message = "Audit log not found" });
        }

        return Ok(log);
    }
}


