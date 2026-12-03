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



    [HttpGet("project/{id:int}")]
    public async Task<ActionResult<Task>> GetTasksByProjectId(int id)
    {
        var task = await _taskService.GetTasksByProjectIdAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    // PUT: api/Task/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutProject(int id, UpdateTaskDto dto)
    {
        var updated = await _taskService.UpdateTaskAsync(id, dto);

        if (!updated)
        {
            return NotFound();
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
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTask(int? id)
    {
        var task = await _taskService.DeleteTaskAsync(id);
        if (task == false)
        {
            return NotFound();
        }
        return Ok();
    }


}
