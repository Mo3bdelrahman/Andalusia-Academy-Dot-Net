using Microsoft.AspNetCore.Mvc;
using Session10.GlobalExceptionMiddleware.Models;
using Session10.GlobalExceptionMiddleware.Services;

namespace Session10.GlobalExceptionMiddleware.Controllers;

// ===== 6.3 A clean controller (notes §6.3) =====
// No try/catch, no null checks: the service throws, the middleware answers.
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_taskService.GetAll());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id) => Ok(_taskService.GetById(id));

    [HttpPost("{id:int}/complete")]
    public IActionResult Complete(int id) => Ok(_taskService.Complete(id));

    [HttpPut("{id:int}/title")]
    public IActionResult Rename(int id, RenameRequest request) => Ok(_taskService.Rename(id, request.Title));

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        _taskService.Delete(id);
        return NoContent();
    }

    [HttpGet("crash")]
    public IActionResult Crash()
    {
        _taskService.Crash();
        return Ok();
    }
}
