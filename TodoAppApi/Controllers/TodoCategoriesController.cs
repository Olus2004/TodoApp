using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Db;
using TodoApp.Db.Models;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoCategoriesController : ControllerBase
    {
        private readonly TodoAppContext _context;

        public TodoCategoriesController(TodoAppContext context)
        {
            _context = context;
        }

        // GET: api/TodoCategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoCategory>>> GetTodoCategories()
        {
            return await _context.TodoCategories
                .Include(c => c.TodoTasks)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        // GET: api/TodoCategories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoCategory>> GetTodoCategory(int id)
        {
            var todoCategory = await _context.TodoCategories
                .Include(c => c.TodoTasks)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (todoCategory == null)
            {
                return NotFound();
            }

            return todoCategory;
        }

        // POST: api/TodoCategories
        [HttpPost]
        public async Task<ActionResult<TodoCategory>> CreateTodoCategory(TodoCategory todoCategory)
        {
            todoCategory.CreatedAt = DateTime.UtcNow;
            
            _context.TodoCategories.Add(todoCategory);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodoCategory), new { id = todoCategory.CategoryId }, todoCategory);
        }

        // PUT: api/TodoCategories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoCategory(int id, TodoCategory todoCategory)
        {
            if (id != todoCategory.CategoryId)
            {
                return BadRequest();
            }

            _context.Entry(todoCategory).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoCategoryExists(id))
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

        // DELETE: api/TodoCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoCategory(int id)
        {
            var todoCategory = await _context.TodoCategories.FindAsync(id);
            if (todoCategory == null)
            {
                return NotFound();
            }

            _context.TodoCategories.Remove(todoCategory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TodoCategoryExists(int id)
        {
            return _context.TodoCategories.Any(e => e.CategoryId == id);
        }
    }
}

