using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Services;
using Task = WebAPI.Models.Task;

[Route("api/[controller]")]
[ApiController]
public class TaskController(ITaskService _taskService, WebAPIContext _context) : ControllerBase
{

    // GET: api/Task
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Task>>> GetTask()
    {
        var tasks = await _taskService.GetTasksAsync();

        return Ok(tasks);
    }

    // GET: api/Task/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Task>> GetTask(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    // PUT: api/Task/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTask(int? id, Task task)
    {
        if (id != task.Id)
        {
            return BadRequest();
        }

        _context.Entry(task).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TaskExists(id))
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

    // POST: api/Task
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Task>> PostTask(CreateTask task)
    {

        var newTask = await _taskService.CreateTaskAsync(task);

        return Ok(newTask);

    }


    // DELETE: api/Task/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int? id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TaskExists(int? id)
    {
        return _context.Tasks.Any(e => e.Id == id);
    }
}
