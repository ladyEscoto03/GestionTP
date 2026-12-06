using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Services;
using Task = WebAPI.Models.Task;


[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ProjectController (IProjectService _projectService, WebAPIContext _context) : ControllerBase
{
  
    // GET: api/Project
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Project>>> GetProject()
    {
        var projects = await _projectService.GetProjectsAsync();

        return Ok(projects);
    }

    // GET: api/Project/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Project>> GetProject(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }




    [HttpGet("tasksByProjectId/{id:int}")]
    public async Task<ActionResult<Task>> GetTasksByProjectId(int id)
    {
        var task = await _projectService.GetTasksByProjectIdAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }


    // PUT: api/Project/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutProject(int id,UpdateProjectDto dto)
    {
        var updated = await _projectService.UpdateProjectAsync(id, dto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }


    // POST: api/Project
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Project>> PostProject(CreatedProjectDto project)
    {

        var newProject = await _projectService.CreateProjectAsync(project);

        return Ok(newProject);
      
    }

    // DELETE: api/Project/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var disabled = await _projectService.DisableProjectAsync(id);

        if (!disabled)
        {
            return NotFound();
        }

        return NoContent();
    }

}
