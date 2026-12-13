using Microsoft.AspNetCore.Mvc;
using Session12.Pagination.Models;
using Session12.Pagination.Services;

namespace Session12.Pagination.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(TaskService service) : ControllerBase
{
    // GET /api/tasks?page=2&pageSize=5   (no parameters → page 1, 20 items)
    [HttpGet]
    public IActionResult GetAll([FromQuery] PaginationParams pagination) =>
        Ok(service.GetPage(pagination));

    // The deck's PaginationParams, to compare edge cases.
    [HttpGet("deck")]
    public IActionResult GetAllDeck([FromQuery] DeckPaginationParams pagination) =>
        Ok(service.GetPageDeck(pagination));

    // GET /api/tasks/cursor?pageSize=5   then   ?cursor=<nextCursor>&pageSize=5
    [HttpGet("cursor")]
    public IActionResult GetByCursor([FromQuery] string? cursor, [FromQuery] int pageSize = 20)
    {
        if (!TaskService.TryDecodeCursor(cursor, out int? lastId))
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid cursor", detail: "Send back the nextCursor value from the previous page, unchanged.");
        }
        return Ok(service.GetAfterCursor(lastId, pageSize));
    }

    // Adds a NEW task (the newest one) to show the offset instability problem (notes §8.3).
    [HttpPost]
    public IActionResult Create(CreateTaskRequest request)
    {
        var task = service.Create(request.Title);
        return Created($"/api/tasks/{task.Id}", task);
    }
}
