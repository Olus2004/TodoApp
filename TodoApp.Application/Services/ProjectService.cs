using Microsoft.EntityFrameworkCore;
using TodoApp.Application.ViewModels;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Application.Services;

public class ProjectService : IProjectService
{
    private readonly ApplicationDbContext _db;

    public ProjectService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<ProjectResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.Projects.AsNoTracking().ToListAsync(cancellationToken);
        return items.Select(Map);
    }

    public async Task<ProjectResponse?> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.ProjectId == id, cancellationToken);
        return project is null ? null : Map(project);
    }

    public async Task<IEnumerable<ProjectResponse>> GetProjectsByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        // Lấy projects mà user là manager
        var managerProjects = await _db.Projects
            .AsNoTracking()
            .Where(p => p.ManagerId == userId)
            .ToListAsync(cancellationToken);

        // Lấy projects mà user là member
        var memberProjectIds = await _db.ProjectMembers
            .AsNoTracking()
            .Where(pm => pm.UserId == userId)
            .Select(pm => pm.ProjectId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var memberProjects = await _db.Projects
            .AsNoTracking()
            .Where(p => memberProjectIds.Contains(p.ProjectId))
            .ToListAsync(cancellationToken);

        // Kết hợp và loại bỏ duplicate
        var allProjects = managerProjects
            .Concat(memberProjects)
            .GroupBy(p => p.ProjectId)
            .Select(g => g.First())
            .ToList();

        return allProjects.Select(Map);
    }

    public async Task<ProjectResponse> CreateAsync(ProjectRequest request, CancellationToken cancellationToken = default)
    {
        var project = new Project
        {
            ProjectName = request.ProjectName,
            Description = request.Description,
            ProjectCode = request.ProjectCode,
            ManagerId = request.ManagerId,
            Status = request.Status,
            Priority = request.Priority,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            CreatedAt = DateTime.UtcNow
        };
        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);
        return Map(project);
    }

    public async Task<ProjectResponse?> UpdateAsync(int id, ProjectRequest request, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.ProjectId == id, cancellationToken);
        if (project is null) return null;

        project.ProjectName = request.ProjectName;
        project.Description = request.Description;
        project.ProjectCode = request.ProjectCode;
        project.ManagerId = request.ManagerId;
        project.Status = request.Status;
        project.Priority = request.Priority;
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        project.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return Map(project);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.ProjectId == id, cancellationToken);
        if (project is null) return false;
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<ProjectMemberResponse>> GetProjectMembersAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var members = await _db.ProjectMembers
            .Where(pm => pm.ProjectId == projectId)
            .Include(pm => pm.User)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        
        return members.Select(MapMember);
    }

    public async Task<ProjectMemberResponse> AddProjectMemberAsync(int projectId, ProjectMemberRequest request, CancellationToken cancellationToken = default)
    {
        // Check if member already exists
        var existing = await _db.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == request.UserId, cancellationToken);
        
        if (existing != null)
        {
            // Update role if exists
            existing.RoleInProject = request.Role;
            await _db.SaveChangesAsync(cancellationToken);
            await _db.Entry(existing).Reference(pm => pm.User).LoadAsync(cancellationToken);
            return MapMember(existing);
        }

        var member = new ProjectMember
        {
            ProjectId = projectId,
            UserId = request.UserId,
            RoleInProject = request.Role,
            JoinedAt = DateTime.UtcNow
        };
        
        _db.ProjectMembers.Add(member);
        await _db.SaveChangesAsync(cancellationToken);
        await _db.Entry(member).Reference(pm => pm.User).LoadAsync(cancellationToken);
        return MapMember(member);
    }

    public async Task<ProjectMemberResponse?> UpdateProjectMemberRoleAsync(int projectId, int memberId, UpdateProjectMemberRoleRequest request, CancellationToken cancellationToken = default)
    {
        var member = await _db.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.MemberId == memberId, cancellationToken);
        
        if (member is null) return null;
        
        member.RoleInProject = request.Role;
        await _db.SaveChangesAsync(cancellationToken);
        await _db.Entry(member).Reference(pm => pm.User).LoadAsync(cancellationToken);
        return MapMember(member);
    }

    public async Task<bool> RemoveProjectMemberAsync(int projectId, int memberId, CancellationToken cancellationToken = default)
    {
        var member = await _db.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.MemberId == memberId, cancellationToken);
        
        if (member is null) return false;
        
        _db.ProjectMembers.Remove(member);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Teams
    public async Task<IEnumerable<TeamResponse>> GetTeamsAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var teams = await _db.Teams
            .Where(t => t.ProjectId == projectId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        
        return teams.Select(MapTeam);
    }

    public async Task<TeamResponse> CreateTeamAsync(int projectId, TeamRequest request, CancellationToken cancellationToken = default)
    {
        var team = new Team
        {
            TeamName = request.TeamName,
            Description = request.Description,
            ProjectId = projectId,
            CreatedAt = DateTime.UtcNow
        };
        
        _db.Teams.Add(team);
        await _db.SaveChangesAsync(cancellationToken);
        return MapTeam(team);
    }

    public async Task<TeamResponse?> UpdateTeamAsync(int projectId, int teamId, TeamRequest request, CancellationToken cancellationToken = default)
    {
        var team = await _db.Teams
            .FirstOrDefaultAsync(t => t.ProjectId == projectId && t.TeamId == teamId, cancellationToken);
        
        if (team is null) return null;
        
        team.TeamName = request.TeamName;
        team.Description = request.Description;
        await _db.SaveChangesAsync(cancellationToken);
        return MapTeam(team);
    }

    public async Task<bool> DeleteTeamAsync(int projectId, int teamId, CancellationToken cancellationToken = default)
    {
        var team = await _db.Teams
            .FirstOrDefaultAsync(t => t.ProjectId == projectId && t.TeamId == teamId, cancellationToken);
        
        if (team is null) return false;
        
        _db.Teams.Remove(team);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Milestones
    public async Task<IEnumerable<MilestoneResponse>> GetMilestonesAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var milestones = await _db.Milestones
            .Where(m => m.ProjectId == projectId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        
        return milestones.Select(MapMilestone);
    }

    public async Task<MilestoneResponse> CreateMilestoneAsync(int projectId, MilestoneRequest request, CancellationToken cancellationToken = default)
    {
        var milestone = new Milestone
        {
            ProjectId = projectId,
            Title = request.MilestoneName,
            Description = request.Description,
            DueDate = request.DueDate,
            Status = request.Status,
            CreatedBy = 1, // TODO: Get from current user context
            CreatedAt = DateTime.UtcNow
        };
        
        _db.Milestones.Add(milestone);
        await _db.SaveChangesAsync(cancellationToken);
        return MapMilestone(milestone);
    }

    public async Task<MilestoneResponse?> UpdateMilestoneAsync(int projectId, int milestoneId, MilestoneRequest request, CancellationToken cancellationToken = default)
    {
        var milestone = await _db.Milestones
            .FirstOrDefaultAsync(m => m.ProjectId == projectId && m.MilestoneId == milestoneId, cancellationToken);
        
        if (milestone is null) return null;
        
        milestone.Title = request.MilestoneName;
        milestone.Description = request.Description;
        milestone.DueDate = request.DueDate;
        milestone.Status = request.Status;
        if (request.Status == 2 && milestone.CompletedAt == null)
        {
            milestone.CompletedAt = DateTime.UtcNow;
        }
        else if (request.Status != 2)
        {
            milestone.CompletedAt = null;
        }
        
        await _db.SaveChangesAsync(cancellationToken);
        return MapMilestone(milestone);
    }

    public async Task<bool> DeleteMilestoneAsync(int projectId, int milestoneId, CancellationToken cancellationToken = default)
    {
        var milestone = await _db.Milestones
            .FirstOrDefaultAsync(m => m.ProjectId == projectId && m.MilestoneId == milestoneId, cancellationToken);
        
        if (milestone is null) return false;
        
        _db.Milestones.Remove(milestone);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Stats
    public async Task<ProjectStatsResponse> GetProjectStatsAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var tasks = await _db.TodoTasks
            .Where(t => t.ProjectId == projectId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        
        var totalTasks = tasks.Count;
        var completedTasks = tasks.Count(t => t.Status == 3); // 3 = Completed
        var inProgressTasks = tasks.Count(t => t.Status == 1); // 1 = In Progress
        var pendingTasks = tasks.Count(t => t.Status == 0); // 0 = Pending/New
        
        var totalMembers = await _db.ProjectMembers
            .Where(pm => pm.ProjectId == projectId)
            .CountAsync(cancellationToken);
        
        var totalTeams = await _db.Teams
            .Where(t => t.ProjectId == projectId)
            .CountAsync(cancellationToken);
        
        var completionRate = totalTasks > 0 ? (int)((double)completedTasks / totalTasks * 100) : 0;
        
        return new ProjectStatsResponse(
            totalTasks,
            completedTasks,
            inProgressTasks,
            pendingTasks,
            totalMembers,
            totalTeams,
            completionRate);
    }

    private static ProjectResponse Map(Project p) =>
        new ProjectResponse(p.ProjectId, p.ProjectName, p.Description, p.ProjectCode, p.Status, p.Priority, p.StartDate, p.EndDate, p.ProgressPercentage);

    private static ProjectMemberResponse MapMember(ProjectMember pm) =>
        new ProjectMemberResponse(
            pm.MemberId,
            pm.ProjectId,
            pm.UserId,
            pm.User?.Username,
            pm.User?.FullName,
            pm.RoleInProject ?? "Member",
            pm.JoinedAt);

    private static TeamResponse MapTeam(Team t) =>
        new TeamResponse(
            t.TeamId,
            t.TeamName,
            t.Description,
            t.ProjectId,
            t.TeamLeaderId,
            t.Department,
            t.CreatedAt);

    private static MilestoneResponse MapMilestone(Milestone m) =>
        new MilestoneResponse(
            m.MilestoneId,
            m.ProjectId ?? 0,
            m.Title,
            m.Description,
            m.DueDate,
            m.Status,
            m.CompletedAt,
            m.CreatedBy,
            m.CreatedAt);
}

