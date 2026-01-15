using TodoApp.Application.ViewModels;

namespace TodoApp.Application.Services;

public interface IAIService
{
    Task<GenerateTaskResponse> GenerateTaskDescriptionAsync(GenerateTaskRequest request, CancellationToken cancellationToken = default);
    Task<List<TaskSuggestion>> GetTaskSuggestionsAsync(int userId, CancellationToken cancellationToken = default);
    Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default);
    Task<ProjectInsights> AnalyzeProjectAsync(int projectId, CancellationToken cancellationToken = default);
}


