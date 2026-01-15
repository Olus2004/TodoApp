using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Services;
using TodoApp.Application.ViewModels;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoTasksController : ControllerBase
{
    private readonly ITodoTaskService _todoTaskService;

    public TodoTasksController(ITodoTaskService todoTaskService)
    {
        _todoTaskService = todoTaskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] short? status, [FromQuery] int? assignedTo)
    {
        var tasks = await _todoTaskService.GetAllAsync();

        // Demo LINQ filtering on in-memory list for simplicity
        if (status.HasValue)
        {
            tasks = tasks.Where(t => t.Status == status.Value);
        }

        if (assignedTo.HasValue)
        {
            tasks = tasks.Where(t => t.AssignedTo == assignedTo.Value);
        }

        return Ok(tasks);
    }

    [HttpGet("user/{userId:int}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        var tasks = await _todoTaskService.GetAllAsync();
        var result = tasks.Where(t => t.AssignedTo == userId);
        return Ok(result);
    }

    [HttpGet("project/{projectId:int}")]
    public async Task<IActionResult> GetByProject(int projectId)
    {
        var tasks = await _todoTaskService.GetAllAsync();
        // Giả sử ProjectId được map trong tương lai; hiện trả về tất cả (placeholder)
        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _todoTaskService.GetByIdAsync(id);
        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoTaskRequest request, [FromQuery] int createdBy)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Ưu tiên createdBy từ query để khớp với frontend (/todotasks?createdBy={userId})
        var normalized = request with
        {
            CreatedBy = createdBy,
            // Đảm bảo có priority và status hợp lệ nếu frontend không gửi
            Priority = request.Priority ?? 2,
            Status = request.Status ?? 1,
            IsRecurring = request.IsRecurring ?? false
        };

        var created = await _todoTaskService.CreateAsync(normalized);
        return CreatedAtAction(nameof(GetById), new { id = created.TaskId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoTaskRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _todoTaskService.UpdateAsync(id, request);
        if (updated is null)
        {
            return NotFound();
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _todoTaskService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        var task = await _todoTaskService.GetByIdAsync(id);
        if (task is null)
        {
            return NotFound();
        }

        var update = new UpdateTodoTaskRequest(
            task.Title,
            task.Description,
            null,
            task.AssignedTo,
            task.Priority,
            3, // giả sử 3 = hoàn thành
            task.DueDate,
            100);

        var updated = await _todoTaskService.UpdateAsync(id, update);
        return Ok(updated);
    }
}

