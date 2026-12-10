using Microsoft.AspNetCore.Mvc;
using Session09.HttpMethods.Models;
using Session09.HttpMethods.Services;

namespace Session09.HttpMethods.Controllers;

// One resource, five methods, the right status code for every outcome (notes §3, §5).
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    // GET /api/tasks  or  /api/tasks?isCompleted=false   → 200. Filters go in the query string, not a body.
    [HttpGet]
    public IActionResult GetAll([FromQuery] bool? isCompleted)
    {
        return Ok(_taskService.GetAll(isCompleted));
    }

    // GET /api/tasks/1 → 200, or 404
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        TaskItem? task = _taskService.GetById(id);
        return task is null ? NotFound() : Ok(task);
    }

    // POST /api/tasks → 201 + Location, or 400
    [HttpPost]
    public IActionResult Create(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            return BadRequest("Title is required.");
        }
        TaskItem created = _taskService.Create(task);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/tasks/1 → 200 with the replaced task, 404, or 400
    [HttpPut("{id:int}")]
    public IActionResult Replace(int id, TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            return BadRequest("Title is required.");
        }
        TaskItem? replaced = _taskService.Replace(id, task);
        return replaced is null ? NotFound() : Ok(replaced);
    }

    // PATCH /api/tasks/1 → 200 with the updated task, 404, or 400
    [HttpPatch("{id:int}")]
    public IActionResult Update(int id, TaskPatch patch)
    {
        if (patch.Title is not null && string.IsNullOrWhiteSpace(patch.Title))
        {
            return BadRequest("Title can't be empty.");
        }
        TaskItem? updated = _taskService.Update(id, patch);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE /api/tasks/1 → 204 (no body), or 404 if it isn't there (any more)
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return _taskService.Delete(id) ? NoContent() : NotFound();
    }
}
