using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

[Route("api/[controller]")]
[ApiController]
public class PriorityController : ControllerBase
{
    private readonly WebAPIContext _context;
    public PriorityController(WebAPIContext context)
    {
        _context = context;
    }

    // GET: api/Priority
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Priority>>> GetPriority()
    {
        return await _context.Priorities.ToListAsync();
    }

    // GET: api/Priority/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Priority>> GetPriority(int id)
    {
        var priority = await _context.Priorities.FindAsync(id);

        if (priority == null)
        {
            return NotFound();
        }

        return priority;
    }

    // PUT: api/Priority/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPriority(int? id, Priority priority)
    {
        if (id != priority.Id)
        {
            return BadRequest();
        }

        _context.Entry(priority).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PriorityExists(id))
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

    // POST: api/Priority
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Priority>> PostPriority(Priority priority)
    {
        _context.Priorities.Add(priority);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetPriority", new { id = priority.Id }, priority);
    }

    // DELETE: api/Priority/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePriority(int? id)
    {
        var priority = await _context.Priorities.FindAsync(id);
        if (priority == null)
        {
            return NotFound();
        }

        _context.Priorities.Remove(priority);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PriorityExists(int? id)
    {
        return _context.Priorities.Any(e => e.Id == id);
    }
}
