using GestionTP.DTOs;
using GestionTP.Models;
using GestionTP.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionTP.Controllers
{
    public class ProjectController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly IManagementService _managementService;

        public ProjectController(IProjectService projectService, IManagementService managementService)
        {
            _projectService = projectService;
            _managementService = managementService;
        }

        // GET: ProjectController
        public async Task<IActionResult> Index()
        {
            var project = await _projectService.GetProjectsAsync();

            var model = project.Select(p => new Project
            {
                Id= p.Id,
                Name= p.Name,
                Description= p.Description,
                StartDate= p.StartDate,
                EstimatedCompletionDate= p.EstimatedCompletionDate,
                CreatedAt= p.CreatedAt,
                Status= p.Status,
                ResponsibleUserName= p.ResponsibleUserName,
            }).ToList();
         
            return View(model);
        }

        // GET: ProjectController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // GET: ProjectController/Create
        public async Task<ActionResult> Create()
        {
            var users = await _managementService.GetUsersManagementAsync();
            
            ViewBag.Users = users;
        
            return View();
        }

        // POST: ProjectController/Create


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatedProjectDto model)
        {
            var result = await _projectService.CreateProjectAsync(model);

            if (result)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: ProjectController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            var model = new UpdateProjectDto(
                project.Id,
                project.Name,
                project.Description,
                project.StartDate,
                project.EstimatedCompletionDate,
                project.StatusId,
                project.ResponsibleUserId
                );

            var users = await _managementService.GetUsersManagementAsync();
            var statuses = await _managementService.GetStatusesManagementAsync();
            ViewBag.Users = users;
            ViewBag.Statuses = statuses;




            return View(model);
        }

        // POST: ProjectController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateProjectDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _projectService.UpdateProjectAsync(id, model);

            if (result)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: ProjectController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // POST: ProjectController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteAsync(int id, IFormCollection collection)
        {
            var result = await _projectService.DisableProjectAsync(id);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }

            return View();
        }
    }
}
