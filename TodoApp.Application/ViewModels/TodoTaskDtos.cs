namespace TodoApp.Application.ViewModels;

public record TodoTaskResponse(
    int TaskId,
    string Title,
    string? Description,
    int? CategoryId,
    string? CategoryName,
    int? ProjectId,
    string? ProjectName,
    int CreatedBy,
    string? CreatorName,
    int? AssignedTo,
    string? AssigneeName,
    short Priority,
    short Status,
    int ProgressPercentage,
    DateTime? StartDate,
    DateTime? DueDate,
    DateTime? CompletedAt,
    decimal? EstimatedHours,
    decimal? ActualHours,
    string? Tags,
    bool IsRecurring,
    int? ParentTaskId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CreateTodoTaskRequest(
    string Title,
    string? Description,
    int? CategoryId,
    int CreatedBy,
    int? AssignedTo,
    short? Priority,
    short? Status,
    DateTime? DueDate,
    int? ProjectId,
    DateTime? StartDate,
    decimal? EstimatedHours,
    string? Tags,
    bool? IsRecurring,
    int? ParentTaskId);

public record UpdateTodoTaskRequest(
    string Title,
    string? Description,
    int? CategoryId,
    int? AssignedTo,
    short Priority,
    short Status,
    DateTime? DueDate,
    int ProgressPercentage);

