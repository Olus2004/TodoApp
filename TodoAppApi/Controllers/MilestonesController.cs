using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Db;
using TodoApp.Db.Models;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MilestonesController : ControllerBase
    {
        private readonly TodoAppContext _context;

        public MilestonesController(TodoAppContext context)
        {
            _context = context;
        }

        // GET: api/Milestones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Milestone>>> GetMilestones()
        {
            return await _context.Milestones
                .Include(m => m.Project)
                .Include(m => m.CreatedByNavigation)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        // GET: api/Milestones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Milestone>> GetMilestone(int id)
        {
            var milestone = await _context.Milestones
                .Include(m => m.Project)
                .Include(m => m.CreatedByNavigation)
                .FirstOrDefaultAsync(m => m.MilestoneId == id);

            if (milestone == null)
            {
                return NotFound();
            }

            return milestone;
        }

        // GET: api/Milestones/project/5
        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<Milestone>>> GetMilestonesByProject(int projectId)
        {
            return await _context.Milestones
                .Where(m => m.ProjectId == projectId)
                .Include(m => m.CreatedByNavigation)
                .OrderBy(m => m.DueDate)
                .ToListAsync();
        }

        // POST: api/Milestones
        [HttpPost]
        public async Task<ActionResult<Milestone>> CreateMilestone(Milestone milestone)
        {
            milestone.CreatedAt = DateTime.UtcNow;
            
            _context.Milestones.Add(milestone);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMilestone), new { id = milestone.MilestoneId }, milestone);
        }

        // PUT: api/Milestones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMilestone(int id, Milestone milestone)
        {
            if (id != milestone.MilestoneId)
            {
                return BadRequest();
            }

            _context.Entry(milestone).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MilestoneExists(id))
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

        // PUT: api/Milestones/5/complete
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteMilestone(int id)
        {
            var milestone = await _context.Milestones.FindAsync(id);
            if (milestone == null)
            {
                return NotFound();
            }

            milestone.Status = 1; // Assuming 1 means completed
            milestone.CompletedAt = DateTime.UtcNow;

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

        // DELETE: api/Milestones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMilestone(int id)
        {
            var milestone = await _context.Milestones.FindAsync(id);
            if (milestone == null)
            {
                return NotFound();
            }

            _context.Milestones.Remove(milestone);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MilestoneExists(int id)
        {
            return _context.Milestones.Any(e => e.MilestoneId == id);
        }
    }
}

