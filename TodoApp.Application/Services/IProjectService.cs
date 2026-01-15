using TodoApp.Application.ViewModels;

namespace TodoApp.Application.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProjectResponse?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectResponse>> GetProjectsByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<ProjectResponse> CreateAsync(ProjectRequest request, CancellationToken cancellationToken = default);
    Task<ProjectResponse?> UpdateAsync(int id, ProjectRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    
    // Project Members
    Task<IEnumerable<ProjectMemberResponse>> GetProjectMembersAsync(int projectId, CancellationToken cancellationToken = default);
    Task<ProjectMemberResponse> AddProjectMemberAsync(int projectId, ProjectMemberRequest request, CancellationToken cancellationToken = default);
    Task<ProjectMemberResponse?> UpdateProjectMemberRoleAsync(int projectId, int memberId, UpdateProjectMemberRoleRequest request, CancellationToken cancellationToken = default);
    Task<bool> RemoveProjectMemberAsync(int projectId, int memberId, CancellationToken cancellationToken = default);
    
    // Teams
    Task<IEnumerable<TeamResponse>> GetTeamsAsync(int projectId, CancellationToken cancellationToken = default);
    Task<TeamResponse> CreateTeamAsync(int projectId, TeamRequest request, CancellationToken cancellationToken = default);
    Task<TeamResponse?> UpdateTeamAsync(int projectId, int teamId, TeamRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteTeamAsync(int projectId, int teamId, CancellationToken cancellationToken = default);
    
    // Milestones
    Task<IEnumerable<MilestoneResponse>> GetMilestonesAsync(int projectId, CancellationToken cancellationToken = default);
    Task<MilestoneResponse> CreateMilestoneAsync(int projectId, MilestoneRequest request, CancellationToken cancellationToken = default);
    Task<MilestoneResponse?> UpdateMilestoneAsync(int projectId, int milestoneId, MilestoneRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteMilestoneAsync(int projectId, int milestoneId, CancellationToken cancellationToken = default);
    
    // Stats
    Task<ProjectStatsResponse> GetProjectStatsAsync(int projectId, CancellationToken cancellationToken = default);
}

