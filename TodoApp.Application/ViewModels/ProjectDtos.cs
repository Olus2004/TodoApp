namespace TodoApp.Application.ViewModels;

public record ProjectRequest(
    string ProjectName,
    string? Description,
    string? ProjectCode,
    int ManagerId,
    short Status,
    short Priority,
    DateTime? StartDate,
    DateTime? EndDate);

public record ProjectResponse(
    int ProjectId,
    string ProjectName,
    string? Description,
    string? ProjectCode,
    short Status,
    short Priority,
    DateTime? StartDate,
    DateTime? EndDate,
    int ProgressPercentage);

public record ProjectMemberRequest(
    int UserId,
    string Role);

public record ProjectMemberResponse(
    int ProjectMemberId,
    int ProjectId,
    int UserId,
    string? UserName,
    string? FullName,
    string Role,
    DateTime JoinedAt);

public record UpdateProjectMemberRoleRequest(string Role);

// Teams
public record TeamRequest(
    string TeamName,
    string? Description);

public record TeamResponse(
    int TeamId,
    string TeamName,
    string? Description,
    int? ProjectId,
    int? TeamLeaderId,
    string? Department,
    DateTime CreatedAt);

// Milestones
public record MilestoneRequest(
    string MilestoneName,
    string? Description,
    DateTime? DueDate,
    short Status);

public record MilestoneResponse(
    int MilestoneId,
    int ProjectId,
    string MilestoneName,
    string? Description,
    DateTime? DueDate,
    short Status,
    DateTime? CompletedAt,
    int CreatedBy,
    DateTime CreatedAt);

// Stats
public record ProjectStatsResponse(
    int TotalTasks,
    int CompletedTasks,
    int InProgressTasks,
    int PendingTasks,
    int TotalMembers,
    int TotalTeams,
    int CompletionRate);

