using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Services;
using TodoApp.Application.ViewModels;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly ApplicationDbContext _db;

    public ProjectsController(IProjectService projectService, ApplicationDbContext db)
    {
        _projectService = projectService;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _projectService.GetAllAsync();
        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var project = await _projectService.GetAsync(id);
        return project is null ? NotFound() : Ok(project);
    }

    [HttpGet("manager/{managerId:int}")]
    public async Task<IActionResult> GetByManager(int managerId)
    {
        if (managerId <= 0)
        {
            return BadRequest("Invalid manager ID");
        }
        
        // Chỉ lấy projects mà user là manager hoặc member
        var userProjects = await _projectService.GetProjectsByUserIdAsync(managerId);
        return Ok(userProjects);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProjectRequest request)
    {
        // Kiểm tra quyền: chỉ cho phép role_id = 1, 2, 3
        if (!Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) || 
            !int.TryParse(userIdHeader, out var userId))
        {
            return Unauthorized(new { message = "User ID not found in request" });
        }

        // Lấy roles của user
        var userRoles = await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        // Kiểm tra xem user có role_id = 1, 2, hoặc 3 không
        var allowedRoles = new[] { 1, 2, 3 };
        if (!userRoles.Any(roleId => allowedRoles.Contains(roleId)))
        {
            return StatusCode(403, new { message = "Bạn không có quyền tạo dự án. Chỉ có Admin, Manager hoặc Project Manager mới có thể tạo dự án." });
        }

        var project = await _projectService.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = project.ProjectId }, project);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProjectRequest request)
    {
        // Kiểm tra quyền: chỉ cho phép role_id = 1, 2, 3
        if (!Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) || 
            !int.TryParse(userIdHeader, out var userId))
        {
            return Unauthorized(new { message = "User ID not found in request" });
        }

        // Lấy roles của user
        var userRoles = await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        // Kiểm tra xem user có role_id = 1, 2, hoặc 3 không
        var allowedRoles = new[] { 1, 2, 3 };
        if (!userRoles.Any(roleId => allowedRoles.Contains(roleId)))
        {
            return StatusCode(403, new { message = "Bạn không có quyền chỉnh sửa dự án. Chỉ có Admin, Manager hoặc Project Manager mới có thể chỉnh sửa dự án." });
        }

        var project = await _projectService.UpdateAsync(id, request);
        return project is null ? NotFound() : Ok(project);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Kiểm tra quyền: chỉ cho phép role_id = 1, 2, 3
        if (!Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) || 
            !int.TryParse(userIdHeader, out var userId))
        {
            return Unauthorized(new { message = "User ID not found in request" });
        }

        // Lấy roles của user
        var userRoles = await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        // Kiểm tra xem user có role_id = 1, 2, hoặc 3 không
        var allowedRoles = new[] { 1, 2, 3 };
        if (!userRoles.Any(roleId => allowedRoles.Contains(roleId)))
        {
            return StatusCode(403, new { message = "Bạn không có quyền xóa dự án. Chỉ có Admin, Manager hoặc Project Manager mới có thể xóa dự án." });
        }

        var deleted = await _projectService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    // Project Members
    [HttpGet("{projectId:int}/members")]
    public async Task<IActionResult> GetProjectMembers(int projectId)
    {
        var members = await _projectService.GetProjectMembersAsync(projectId);
        return Ok(members);
    }

    [HttpPost("{projectId:int}/members")]
    public async Task<IActionResult> AddProjectMember(int projectId, [FromBody] ProjectMemberRequest request)
    {
        var member = await _projectService.AddProjectMemberAsync(projectId, request);
        return Ok(member);
    }

    [HttpPut("{projectId:int}/members/{memberId:int}")]
    public async Task<IActionResult> UpdateProjectMemberRole(int projectId, int memberId, [FromBody] UpdateProjectMemberRoleRequest request)
    {
        var member = await _projectService.UpdateProjectMemberRoleAsync(projectId, memberId, request);
        return member is null ? NotFound() : Ok(member);
    }

    [HttpDelete("{projectId:int}/members/{memberId:int}")]
    public async Task<IActionResult> RemoveProjectMember(int projectId, int memberId)
    {
        var deleted = await _projectService.RemoveProjectMemberAsync(projectId, memberId);
        return deleted ? NoContent() : NotFound();
    }

    // Teams
    [HttpGet("{projectId:int}/teams")]
    public async Task<IActionResult> GetTeams(int projectId)
    {
        var teams = await _projectService.GetTeamsAsync(projectId);
        return Ok(teams);
    }

    [HttpPost("{projectId:int}/teams")]
    public async Task<IActionResult> CreateTeam(int projectId, [FromBody] TeamRequest request)
    {
        var team = await _projectService.CreateTeamAsync(projectId, request);
        return Ok(team);
    }

    [HttpPut("{projectId:int}/teams/{teamId:int}")]
    public async Task<IActionResult> UpdateTeam(int projectId, int teamId, [FromBody] TeamRequest request)
    {
        var team = await _projectService.UpdateTeamAsync(projectId, teamId, request);
        return team is null ? NotFound() : Ok(team);
    }

    [HttpDelete("{projectId:int}/teams/{teamId:int}")]
    public async Task<IActionResult> DeleteTeam(int projectId, int teamId)
    {
        var deleted = await _projectService.DeleteTeamAsync(projectId, teamId);
        return deleted ? NoContent() : NotFound();
    }

    // Milestones
    [HttpGet("{projectId:int}/milestones")]
    public async Task<IActionResult> GetMilestones(int projectId)
    {
        var milestones = await _projectService.GetMilestonesAsync(projectId);
        return Ok(milestones);
    }

    [HttpPost("{projectId:int}/milestones")]
    public async Task<IActionResult> CreateMilestone(int projectId, [FromBody] MilestoneRequest request)
    {
        var milestone = await _projectService.CreateMilestoneAsync(projectId, request);
        return Ok(milestone);
    }

    [HttpPut("{projectId:int}/milestones/{milestoneId:int}")]
    public async Task<IActionResult> UpdateMilestone(int projectId, int milestoneId, [FromBody] MilestoneRequest request)
    {
        var milestone = await _projectService.UpdateMilestoneAsync(projectId, milestoneId, request);
        return milestone is null ? NotFound() : Ok(milestone);
    }

    [HttpDelete("{projectId:int}/milestones/{milestoneId:int}")]
    public async Task<IActionResult> DeleteMilestone(int projectId, int milestoneId)
    {
        var deleted = await _projectService.DeleteMilestoneAsync(projectId, milestoneId);
        return deleted ? NoContent() : NotFound();
    }

    // Stats
    [HttpGet("{projectId:int}/stats")]
    public async Task<IActionResult> GetProjectStats(int projectId)
    {
        var stats = await _projectService.GetProjectStatsAsync(projectId);
        return Ok(stats);
    }
}

