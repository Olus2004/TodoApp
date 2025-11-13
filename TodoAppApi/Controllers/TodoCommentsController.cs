using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Db;
using TodoApp.Db.Models;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoCommentsController : ControllerBase
    {
        private readonly TodoAppContext _context;

        public TodoCommentsController(TodoAppContext context)
        {
            _context = context;
        }

        // GET: api/TodoComments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoComment>>> GetTodoComments()
        {
            return await _context.TodoComments
                .Include(c => c.User)
                .Include(c => c.Task)
                .Include(c => c.ParentComment)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        // GET: api/TodoComments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoComment>> GetTodoComment(int id)
        {
            var todoComment = await _context.TodoComments
                .Include(c => c.User)
                .Include(c => c.Task)
                .Include(c => c.ParentComment)
                .Include(c => c.InverseParentComment)
                .FirstOrDefaultAsync(c => c.CommentId == id);

            if (todoComment == null)
            {
                return NotFound();
            }

            return todoComment;
        }

        // GET: api/TodoComments/task/5
        [HttpGet("task/{taskId}")]
        public async Task<ActionResult<IEnumerable<TodoComment>>> GetCommentsByTask(int taskId)
        {
            return await _context.TodoComments
                .Where(c => c.TaskId == taskId && c.ParentCommentId == null)
                .Include(c => c.User)
                .Include(c => c.InverseParentComment)
                    .ThenInclude(reply => reply.User)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        // POST: api/TodoComments
        [HttpPost]
        public async Task<ActionResult<TodoComment>> CreateTodoComment(TodoComment todoComment)
        {
            todoComment.CreatedAt = DateTime.UtcNow;
            todoComment.IsEdited = false;
            
            _context.TodoComments.Add(todoComment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodoComment), new { id = todoComment.CommentId }, todoComment);
        }

        // PUT: api/TodoComments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoComment(int id, TodoComment todoComment)
        {
            if (id != todoComment.CommentId)
            {
                return BadRequest();
            }

            todoComment.UpdatedAt = DateTime.UtcNow;
            todoComment.IsEdited = true;
            _context.Entry(todoComment).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoCommentExists(id))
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

        // DELETE: api/TodoComments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoComment(int id)
        {
            var todoComment = await _context.TodoComments.FindAsync(id);
            if (todoComment == null)
            {
                return NotFound();
            }

            _context.TodoComments.Remove(todoComment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TodoCommentExists(int id)
        {
            return _context.TodoComments.Any(e => e.CommentId == id);
        }
    }
}

