using GestionTP.DTOs;
using GestionTP.Models;
using GestionTP.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task = GestionTP.Models.Task;

namespace GestionTP.Controllers
{
    public class TaskController : Controller
    {

        private readonly ITaskService _taskService;
        private readonly IManagementService _managementService;
        private readonly IProjectService _projectService;

        public TaskController(ITaskService taskService, IManagementService managementService,IProjectService projectService)
        {
            _taskService = taskService;
            _managementService = managementService;
            _projectService = projectService;
        }


        // GET: TaskController
        public async Task<ActionResult> Index()
        {
            var tasks = await _taskService.GetTasksAsync();

            var model = tasks.Select(p => new Task
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                CreatedAt = p.CreatedAt,
                DueDate = p.DueDate,
                ProjectName=p.Project,
                AssignedUserName=p.ResponsibleUserName,
                PriorityName = p.Priority,
                Status=p.Status,
            }).ToList();
            return View(model);
        }

        // GET: TaskController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TaskController/Create
        public async Task<ActionResult> CreateAsync(int projectId)
        {
            var users = await _managementService.GetUsersManagementAsync();
            var statuses = await _managementService.GetStatusesManagementAsync();
            var priorities = await _managementService.GetPrioritiesManagementAsync();
            ViewBag.Users = users;
            ViewBag.Statuses = statuses;
            ViewBag.Priorities = priorities;

            var project= await _projectService.GetProjectByIdAsync(projectId);

            return View(project);
        }

        // POST: TaskController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateAsync(CreateTask dto)
        {
            var result = await _taskService.CreateTaskAsync(dto);

            if (result)
            {
                return RedirectToAction("Index");
            }
            return View(result);
        }

        // GET: TaskController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TaskController/Edit/5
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

        // GET: TaskController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TaskController/Delete/5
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
