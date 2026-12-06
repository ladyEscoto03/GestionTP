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
        public async Task<IActionResult> Create(int id)
        {
            ViewBag.Users = await _managementService.GetUsersManagementAsync();
            ViewBag.Statuses = await _managementService.GetStatusesManagementAsync();
            ViewBag.Priorities = await _managementService.GetPrioritiesManagementAsync();

            var model = new CreateTask(
                "",
                "",
                DateTime.Now,
                id,
                0,
                0,
                0
            );

            return View(model);
        }

        // POST: TaskController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CreateTask dto)
        {
            var result = await _taskService.CreateTaskAsync(dto);

            if (result)
            {
                return RedirectToAction("Index");
            }
            return View(result);
        }

        // GET: TaskController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);

            if (task == null)
            {
                return NotFound();
            }
         
            var model = new UpdateTaskDto(
                task.Id,
                task.Title,
                task.Description,
                task.DueDate,
                task.StatusId,
                task.AssignedUserId,
                task.PriorityId
                );

            ViewBag.Users = await _managementService.GetUsersManagementAsync();
            ViewBag.Statuses = await _managementService.GetStatusesManagementAsync();
            ViewBag.Priorities = await _managementService.GetPrioritiesManagementAsync();

            return View(model);
        }

        // POST: TaskController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, UpdateTaskDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Users = await _managementService.GetUsersManagementAsync();
                ViewBag.Statuses = await _managementService.GetStatusesManagementAsync();
                ViewBag.Priorities = await _managementService.GetPrioritiesManagementAsync();

                return View(model);
            }

            var result = await _taskService.UpdateTaskAsync(id, model);

            if (result)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Users = await _managementService.GetUsersManagementAsync();
            ViewBag.Statuses = await _managementService.GetStatusesManagementAsync();
            ViewBag.Priorities = await _managementService.GetPrioritiesManagementAsync();

            return View(model);
        }

        // GET: TaskController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        // POST: TaskController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, IFormCollection collection)
        {
            var result = await _taskService.DeleteTaskAsync(id);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }
            return View();
        }
    }
}
