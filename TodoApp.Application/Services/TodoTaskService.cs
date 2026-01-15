using Microsoft.EntityFrameworkCore;
using TodoApp.Application.ViewModels;
using TodoApp.Core.Interfaces;
using TodoApp.Core.Models;

namespace TodoApp.Application.Services;

public class TodoTaskService : ITodoTaskService
{
    private readonly ITodoTaskRepository _repository;

    public TodoTaskService(ITodoTaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TodoTaskResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tasks = await _repository.GetAllAsync(cancellationToken);
        return tasks.Select(MapToResponse);
    }

    public async Task<TodoTaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _repository.GetByIdAsync(id, cancellationToken);
        return task is null ? null : MapToResponse(task);
    }

    public async Task<TodoTaskResponse> CreateAsync(CreateTodoTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = new TodoTask
        {
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            ProjectId = request.ProjectId,
            CreatedBy = request.CreatedBy,
            AssignedTo = request.AssignedTo,
            Priority = request.Priority ?? 2,
            Status = request.Status ?? 1,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            EstimatedHours = request.EstimatedHours,
            Tags = request.Tags,
            IsRecurring = request.IsRecurring ?? false,
            ParentTaskId = request.ParentTaskId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(task, cancellationToken);
        return MapToResponse(created);
    }

    public async Task<TodoTaskResponse?> UpdateAsync(int id, UpdateTodoTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = await _repository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return null;
        }

        task.Title = request.Title;
        task.Description = request.Description;
        task.CategoryId = request.CategoryId;
        task.AssignedTo = request.AssignedTo;
        task.Priority = request.Priority;
        task.Status = request.Status;
        task.DueDate = request.DueDate;
        task.ProgressPercentage = request.ProgressPercentage;
        task.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(task, cancellationToken);
        return MapToResponse(task);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _repository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return false;
        }

        await _repository.DeleteAsync(task, cancellationToken);
        return true;
    }

    private static TodoTaskResponse MapToResponse(TodoTask task)
    {
        return new TodoTaskResponse(
            task.TaskId,
            task.Title,
            task.Description,
            task.CategoryId,
            task.Category?.CategoryName,
            task.ProjectId,
            task.Project?.ProjectName,
            task.CreatedBy,
            task.CreatedByUser?.FullName ?? task.CreatedByUser?.Username,
            task.AssignedTo,
            task.AssignedToUser?.FullName ?? task.AssignedToUser?.Username,
            task.Priority,
            task.Status,
            task.ProgressPercentage,
            task.StartDate,
            task.DueDate,
            task.CompletedAt,
            task.EstimatedHours,
            task.ActualHours,
            task.Tags,
            task.IsRecurring,
            task.ParentTaskId,
            task.CreatedAt,
            task.UpdatedAt);
    }
}

