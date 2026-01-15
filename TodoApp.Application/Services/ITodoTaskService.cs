using TodoApp.Application.ViewModels;

namespace TodoApp.Application.Services;

public interface ITodoTaskService
{
    Task<IEnumerable<TodoTaskResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TodoTaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TodoTaskResponse> CreateAsync(CreateTodoTaskRequest request, CancellationToken cancellationToken = default);
    Task<TodoTaskResponse?> UpdateAsync(int id, UpdateTodoTaskRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

