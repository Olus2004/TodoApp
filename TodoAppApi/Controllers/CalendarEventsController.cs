using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Db;
using TodoApp.Db.Models;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalendarEventsController : ControllerBase
    {
        private readonly TodoAppContext _context;

        public CalendarEventsController(TodoAppContext context)
        {
            _context = context;
        }

        // GET: api/CalendarEvents
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CalendarEvent>>> GetCalendarEvents()
        {
            return await _context.CalendarEvents
                .Include(e => e.User)
                .OrderBy(e => e.StartTime)
                .ToListAsync();
        }

        // GET: api/CalendarEvents/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CalendarEvent>> GetCalendarEvent(int id)
        {
            var calendarEvent = await _context.CalendarEvents
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (calendarEvent == null)
            {
                return NotFound();
            }

            return calendarEvent;
        }

        // GET: api/CalendarEvents/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<CalendarEvent>>> GetEventsByUser(int userId)
        {
            return await _context.CalendarEvents
                .Where(e => e.UserId == userId)
                .OrderBy(e => e.StartTime)
                .ToListAsync();
        }

        // GET: api/CalendarEvents/user/5/date/2024-01-01
        [HttpGet("user/{userId}/date/{date}")]
        public async Task<ActionResult<IEnumerable<CalendarEvent>>> GetEventsByDate(int userId, DateTime date)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _context.CalendarEvents
                .Where(e => e.UserId == userId && 
                           e.StartTime >= startOfDay && 
                           e.StartTime < endOfDay)
                .OrderBy(e => e.StartTime)
                .ToListAsync();
        }

        // GET: api/CalendarEvents/user/5/range?startDate=2024-01-01&endDate=2024-01-31
        [HttpGet("user/{userId}/range")]
        public async Task<ActionResult<IEnumerable<CalendarEvent>>> GetEventsByDateRange(
            int userId, 
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            return await _context.CalendarEvents
                .Where(e => e.UserId == userId && 
                           e.StartTime >= startDate && 
                           e.StartTime <= endDate)
                .OrderBy(e => e.StartTime)
                .ToListAsync();
        }

        // POST: api/CalendarEvents
        [HttpPost]
        public async Task<ActionResult<CalendarEvent>> CreateCalendarEvent(CalendarEvent calendarEvent)
        {
            calendarEvent.CreatedAt = DateTime.UtcNow;
            
            _context.CalendarEvents.Add(calendarEvent);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCalendarEvent), new { id = calendarEvent.EventId }, calendarEvent);
        }

        // PUT: api/CalendarEvents/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCalendarEvent(int id, CalendarEvent calendarEvent)
        {
            if (id != calendarEvent.EventId)
            {
                return BadRequest();
            }

            _context.Entry(calendarEvent).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CalendarEventExists(id))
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

        // DELETE: api/CalendarEvents/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCalendarEvent(int id)
        {
            var calendarEvent = await _context.CalendarEvents.FindAsync(id);
            if (calendarEvent == null)
            {
                return NotFound();
            }

            _context.CalendarEvents.Remove(calendarEvent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CalendarEventExists(int id)
        {
            return _context.CalendarEvents.Any(e => e.EventId == id);
        }
    }
}

