using Microsoft.EntityFrameworkCore;
using TodoApp.Core.Interfaces;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories;

public class TodoTaskRepository : ITodoTaskRepository
{
    private readonly ApplicationDbContext _context;

    public TodoTaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TodoTask>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TodoTasks
            .Include(t => t.Category)
            .Include(t => t.AssignedToUser)
            .Include(t => t.CreatedByUser)
            .Include(t => t.Project)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TodoTask?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TodoTasks
            .Include(t => t.Category)
            .Include(t => t.AssignedToUser)
            .Include(t => t.CreatedByUser)
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.TaskId == id, cancellationToken);
    }

    public async Task<List<TodoTask>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.TodoTasks
            .Where(t => t.CreatedBy == userId || t.AssignedTo == userId)
            .Include(t => t.Category)
            .Include(t => t.AssignedToUser)
            .Include(t => t.CreatedByUser)
            .Include(t => t.Project)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<TodoTask> AddAsync(TodoTask task, CancellationToken cancellationToken = default)
    {
        _context.TodoTasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);
        return task;
    }

    public async Task UpdateAsync(TodoTask task, CancellationToken cancellationToken = default)
    {
        _context.TodoTasks.Update(task);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(TodoTask task, CancellationToken cancellationToken = default)
    {
        _context.TodoTasks.Remove(task);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

