using Microsoft.AspNetCore.Mvc;
using Session08.TaskManagerApi.Models.Entities;
using Session08.TaskManagerApi.Services.Interfaces;

namespace Session08.TaskManagerApi.Controllers;

// HTTP in and out only: receive, call the service, return a response (notes §7).
[ApiController]
[Route("api/[controller]")]          // [controller] = "Tasks" → /api/tasks
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService, ITaskService tassskService)
    {
        _taskService = taskService;
    }

    // GET /api/tasks → 200 OK + JSON array
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_taskService.GetAll());
    }

    // GET /api/tasks/2 → 200 OK, or 404 Not Found
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        TaskItem? task = _taskService.GetById(id);
        if (task is null)
        {
            return NotFound();
        }
        return Ok(task);
    }

    // POST /api/tasks → 201 Created + Location: /api/tasks/{newId}
    [HttpPost]
    public IActionResult Create([FromBody] TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            return BadRequest("Title is required.");
        }

        TaskItem created = _taskService.Create(task);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
