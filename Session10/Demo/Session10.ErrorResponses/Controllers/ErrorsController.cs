using Microsoft.AspNetCore.Mvc;
using Session10.ErrorResponses.Models;

namespace Session10.ErrorResponses.Controllers;

[ApiController]
[Route("api/errors")]
public class ErrorsController : ControllerBase
{
    // ===== 3.1 The wrong way (notes §3.1) =====

    // ❌ Too generic: the client can't act on it.
    [HttpGet("bad/generic")]
    public IActionResult BadGeneric() => StatusCode(500, "An error has occurred.");

    // ❌ Leaks internals: exception type, message, file names and line numbers.
    [HttpGet("bad/leak")]
    public IActionResult BadLeak()
    {
        try
        {
            string? title = null;
            return Ok(title!.Length);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.ToString());
        }
    }

    // ❌ 200 with an error inside: every tool thinks it worked (Session 09 §6).
    [HttpGet("bad/ok-with-error")]
    public IActionResult BadOkWithError() => Ok(new { error = "Task 99 not found" });

    // ===== 3.1 The right way (notes §3.1, §4.1) =====

    // ✅ A full ProblemDetails body: type, title, status, detail, instance, traceId.
    [HttpGet("good/tasks/{id:int}")]
    public IActionResult GoodNotFound(int id) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Resource not found",
            detail: $"Task with ID {id} was not found.",
            instance: HttpContext.Request.Path);

    // ✅ The shortest version: NotFound() also returns ProblemDetails, without a detail.
    [HttpGet("good/plain-404")]
    public IActionResult GoodPlainNotFound() => NotFound();

    // ===== 3.2 Three categories (notes §3.2) =====

    // 400: validation error (automatic, by [ApiController]) — see POST tasks below.

    // 422: business error: valid data, but a domain rule says no. Extra fields go in "extensions".
    [HttpPost("good/tasks/{id:int}/close")]
    public IActionResult CloseTask(int id)
    {
        // ProblemDetailsFactory fills in "type" and "traceId" for you (new ProblemDetails { } would not).
        ProblemDetails problem = ProblemDetailsFactory.CreateProblemDetails(
            HttpContext,
            statusCode: StatusCodes.Status422UnprocessableEntity,
            title: "Business rule violated",
            detail: $"Task {id} is already closed.",
            instance: HttpContext.Request.Path);
        problem.Extensions["errorCode"] = "TASK_ALREADY_CLOSED";   // 🆕 machine-readable code for the frontend
        return UnprocessableEntity(problem);
    }

    // 500: unexpected error. Session10.GlobalExceptionMiddleware shows the right way to handle it.

    // ===== 4.3 Validation errors (notes §4.3) =====

    // Invalid body → 400 ValidationProblemDetails before this line ever runs.
    [HttpPost("tasks")]
    public IActionResult CreateTask(CreateTaskRequest request) =>
        Created($"/api/errors/tasks/1", new { id = 1, request.Title, request.DueDate });
}
