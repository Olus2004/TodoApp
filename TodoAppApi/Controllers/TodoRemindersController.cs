using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Db;
using TodoApp.Db.Models;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoRemindersController : ControllerBase
    {
        private readonly TodoAppContext _context;

        public TodoRemindersController(TodoAppContext context)
        {
            _context = context;
        }

        // GET: api/TodoReminders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoReminder>>> GetTodoReminders()
        {
            return await _context.TodoReminders
                .Include(r => r.Task)
                .Include(r => r.User)
                .OrderBy(r => r.ReminderTime)
                .ToListAsync();
        }

        // GET: api/TodoReminders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoReminder>> GetTodoReminder(int id)
        {
            var todoReminder = await _context.TodoReminders
                .Include(r => r.Task)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReminderId == id);

            if (todoReminder == null)
            {
                return NotFound();
            }

            return todoReminder;
        }

        // GET: api/TodoReminders/task/5
        [HttpGet("task/{taskId}")]
        public async Task<ActionResult<IEnumerable<TodoReminder>>> GetRemindersByTask(int taskId)
        {
            return await _context.TodoReminders
                .Where(r => r.TaskId == taskId)
                .Include(r => r.User)
                .OrderBy(r => r.ReminderTime)
                .ToListAsync();
        }

        // GET: api/TodoReminders/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<TodoReminder>>> GetRemindersByUser(int userId)
        {
            return await _context.TodoReminders
                .Where(r => r.UserId == userId)
                .Include(r => r.Task)
                .OrderBy(r => r.ReminderTime)
                .ToListAsync();
        }

        // GET: api/TodoReminders/user/5/upcoming
        [HttpGet("user/{userId}/upcoming")]
        public async Task<ActionResult<IEnumerable<TodoReminder>>> GetUpcomingReminders(int userId)
        {
            var now = DateTime.UtcNow;
            return await _context.TodoReminders
                .Where(r => r.UserId == userId && r.ReminderTime >= now && (r.IsSent == null || r.IsSent == false))
                .Include(r => r.Task)
                .OrderBy(r => r.ReminderTime)
                .ToListAsync();
        }

        // POST: api/TodoReminders
        [HttpPost]
        public async Task<ActionResult<TodoReminder>> CreateTodoReminder(TodoReminder todoReminder)
        {
            todoReminder.CreatedAt = DateTime.UtcNow;
            todoReminder.IsSent = false;
            
            _context.TodoReminders.Add(todoReminder);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodoReminder), new { id = todoReminder.ReminderId }, todoReminder);
        }

        // PUT: api/TodoReminders/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoReminder(int id, TodoReminder todoReminder)
        {
            if (id != todoReminder.ReminderId)
            {
                return BadRequest();
            }

            _context.Entry(todoReminder).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoReminderExists(id))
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

        // PUT: api/TodoReminders/5/mark-sent
        [HttpPut("{id}/mark-sent")]
        public async Task<IActionResult> MarkReminderAsSent(int id)
        {
            var reminder = await _context.TodoReminders.FindAsync(id);
            if (reminder == null)
            {
                return NotFound();
            }

            reminder.IsSent = true;
            reminder.SentAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return NoContent();
        }

        // DELETE: api/TodoReminders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoReminder(int id)
        {
            var todoReminder = await _context.TodoReminders.FindAsync(id);
            if (todoReminder == null)
            {
                return NotFound();
            }

            _context.TodoReminders.Remove(todoReminder);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TodoReminderExists(int id)
        {
            return _context.TodoReminders.Any(e => e.ReminderId == id);
        }
    }
}

