using Microsoft.AspNetCore.Mvc;
using Session10.ValidationErrors.Models;

namespace Session10.ValidationErrors.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    // [ApiController] checks the model BEFORE this method runs: invalid → the factory's 400.
    [HttpPost]
    public IActionResult Create(CreateTaskRequest request)
    {
        // ===== 8.4 A rule only code can check (notes §8.4) =====
        if (request.DueDate is not null && request.DueDate.Value.Date <= DateTime.UtcNow.Date)
        {
            ModelState.AddModelError(nameof(request.DueDate), "DueDate must be in the future.");
            return ValidationProblem(ModelState);       // the same shape as the automatic 400
        }

        return Created("/api/tasks/1", new { id = 1, request.Title, request.Priority, request.DueDate });
    }
}

// The same action under /api/deck-style, to see the deck's factory output.
[ApiController]
[Route("api/deck-style/tasks")]
public class DeckStyleTasksController : ControllerBase
{
    [HttpPost]
    public IActionResult Create(CreateTaskRequest request) => Ok(request);
}
