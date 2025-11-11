using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Db;
using TodoApp.Db.Models;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TodoTasksController : ControllerBase
    {
        private readonly TodoAppContext _context;

        public TodoTasksController(TodoAppContext context)
        {
            _context = context;
        }

        // GET: api/TodoTasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoTask>>> GetTodoTasks()
        {
            return await _context.TodoTasks
                .Include(t => t.Category)
                .Include(t => t.CreatedByNavigation)
                .Include(t => t.AssignedToNavigation)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        // GET: api/TodoTasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoTask>> GetTodoTask(int id)
        {
            var todoTask = await _context.TodoTasks
                .Include(t => t.Category)
                .Include(t => t.CreatedByNavigation)
                .Include(t => t.AssignedToNavigation)
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (todoTask == null)
            {
                return NotFound();
            }

            return todoTask;
        }

        // POST: api/TodoTasks
        [HttpPost]
        public async Task<ActionResult<TodoTask>> PostTodoTask(TodoTask todoTask)
        {
            todoTask.CreatedAt = DateTime.UtcNow;
            todoTask.UpdatedAt = DateTime.UtcNow;
            
            _context.TodoTasks.Add(todoTask);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodoTask), new { id = todoTask.TaskId }, todoTask);
        }

        // PUT: api/TodoTasks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTodoTask(int id, TodoTask todoTask)
        {
            if (id != todoTask.TaskId)
            {
                return BadRequest();
            }

            todoTask.UpdatedAt = DateTime.UtcNow;
            _context.Entry(todoTask).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoTaskExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/TodoTasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoTask(int id)
        {
            var todoTask = await _context.TodoTasks.FindAsync(id);
            if (todoTask == null)
            {
                return NotFound();
            }

            _context.TodoTasks.Remove(todoTask);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TodoTaskExists(int id)
        {
            return _context.TodoTasks.Any(e => e.TaskId == id);
        }
    }
}

