namespace TodoApp.Application.ViewModels;

public record GenerateTaskRequest(
    string UserInput,
    int? ProjectId = null,
    int? AssignedTo = null);

public record GenerateTaskResponse(
    string Title,
    string Description,
    short Priority,
    DateTime? DueDate,
    string? Tags);

public record TaskSuggestion(
    string Title,
    string Description,
    short Priority,
    DateTime? SuggestedDueDate,
    string Reason);

public record ChatRequest(
    string Message,
    int UserId);

public record ChatResponse(
    string Response,
    DateTime Timestamp);

public record ProjectInsights(
    string Summary,
    List<string> Recommendations,
    Dictionary<string, object> Metrics);


