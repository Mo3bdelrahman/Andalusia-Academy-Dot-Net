using Microsoft.AspNetCore.Mvc;
using Session10.ExceptionHandler.Services;

namespace Session10.ExceptionHandler.Controllers;

public record CreateTaskRequest(string Title);

// The controller is exactly as clean as with the hand-written middleware.
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id) => Ok(_taskService.GetById(id));

    [HttpPost]
    public IActionResult Create(CreateTaskRequest request)
    {
        var task = _taskService.Create(request.Title);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPost("{id:int}/complete")]
    public IActionResult Complete(int id) => Ok(_taskService.Complete(id));

    [HttpGet("crash")]
    public IActionResult Crash()
    {
        _taskService.Crash();
        return Ok();
    }
}
