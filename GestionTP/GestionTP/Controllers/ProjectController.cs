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
                ResponsibleUserName= p.ResponsibleUserName,
            }).ToList();
         
            return View(model);
        }

        // GET: ProjectController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProjectController/Create
        public async Task<ActionResult> CreateAsync()
        {
            var users = await _managementService.GetUsersManagementAsync();
            var statuses = await _managementService.GetStatusesManagementAsync();
            var priorities = await _managementService.GetPrioritiesManagementAsync();
            ViewBag.Users = users;
            ViewBag.Statuses = statuses;
            ViewBag.Priorities = priorities;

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
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ProjectController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ProjectController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ProjectController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
