using Microsoft.AspNetCore.Mvc;
using Session10.CommonMistakes.Services;

namespace Session10.CommonMistakes.Controllers;

// ❌ Every action here makes one of the mistakes from notes §10.
[ApiController]
[Route("api/wrong")]
public class WrongController(TaskService service) : ControllerBase
{
    // ❌ 1 + 2: try/catch in the controller, plain Exception → "not found" becomes a 500.
    [HttpGet("tasks/{id:int}")]
    public IActionResult GetTask(int id)
    {
        try
        {
            return Ok(service.GetByIdWrong(id));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    // ❌ 3: the exception message goes to the client: here, a password.
    [HttpGet("tasks")]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(service.GetAllFromDatabase());
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // ❌ 4: swallowing the exception: the database is down, the client sees "200, no tasks".
    [HttpGet("tasks/swallowed")]
    public IActionResult GetAllSwallowed()
    {
        try
        {
            return Ok(service.GetAllFromDatabase());
        }
        catch
        {
            return Ok(Array.Empty<TaskItem>());
        }
    }

    // ❌ 5: choosing the status code by reading the message text.
    [HttpGet("tasks/by-message/{id:int}")]
    public IActionResult GetTaskByMessage(int id)
    {
        try
        {
            return Ok(service.GetByIdWrong(id));
        }
        catch (Exception ex) when (ex.Message.Contains("not found"))   // the message says "does not exist"…
        {
            return NotFound();
        }
        catch (Exception)
        {
            return StatusCode(500);                                      // …so we end up here
        }
    }

    // ❌ 7: WriteAsJsonAsync(problem) resets the Content-Type to application/json.
    [HttpGet("content-type")]
    public async Task WrongContentType()
    {
        Response.StatusCode = 404;
        Response.ContentType = "application/problem+json";
        await Response.WriteAsJsonAsync(new ProblemDetails { Status = 404, Title = "Resource not found" });
    }
}
