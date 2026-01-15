using TodoApp.Core.Models;

namespace TodoApp.Core.Interfaces;

public interface ITodoTaskRepository
{
    Task<List<TodoTask>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TodoTask?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<TodoTask>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<TodoTask> AddAsync(TodoTask task, CancellationToken cancellationToken = default);
    Task UpdateAsync(TodoTask task, CancellationToken cancellationToken = default);
    Task DeleteAsync(TodoTask task, CancellationToken cancellationToken = default);
}

