using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Session10.CommonMistakes.Services;

namespace Session10.CommonMistakes.Controllers;

// ✅ The same actions done right: throw from the service, let the middleware answer.
[ApiController]
[Route("api/right")]
public class RightController(TaskService service) : ControllerBase
{
    // ✅ 1 + 2 + 5: no try/catch; NotFoundException → 404 by its type.
    [HttpGet("tasks/{id:int}")]
    public IActionResult GetTask(int id) => Ok(service.GetById(id));

    // ✅ 3 + 4: let it fly. The middleware logs the secret and sends a generic 500.
    [HttpGet("tasks")]
    public IActionResult GetAll() => Ok(service.GetAllFromDatabase());

    // ✅ 7: pass the content type to WriteAsJsonAsync.
    [HttpGet("content-type")]
    public async Task RightContentType()
    {
        Response.StatusCode = 404;
        await Response.WriteAsJsonAsync(new ProblemDetails { Status = 404, Title = "Resource not found" },
            (JsonSerializerOptions?)null, "application/problem+json");
    }
}
