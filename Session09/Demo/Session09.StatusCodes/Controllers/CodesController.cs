using Microsoft.AspNetCore.Mvc;
using Session09.StatusCodes.Models;

namespace Session09.StatusCodes.Controllers;

// One endpoint per status code from the deck, each with a realistic reason (notes §5).
// Fake "login": the X-User header says who you are, X-Role says your role. Real auth comes later in the course.
[ApiController]
[Route("api/[controller]")]
public class CodesController : ControllerBase
{
    private static readonly HashSet<string> _emails = ["taken@example.com"];
    private static readonly Dictionary<int, bool> _taskClosed = new() { [1] = false, [2] = true };

    // ===== 2xx success (notes §5.2) =====

    // 200 OK: success with a body
    [HttpGet("ok")]
    public IActionResult GetOk() => Ok(new { message = "Here is your data" });

    // 201 Created: a new resource + Location header
    [HttpPost("created")]
    public IActionResult PostCreated() => Created("/api/codes/items/7", new { id = 7, name = "New item" });

    // 204 No Content: success, nothing to send back
    [HttpDelete("items/{id:int}")]
    public IActionResult DeleteItem(int id) => NoContent();

    // ===== 3xx redirection (notes §5.4) =====

    // 301 Moved Permanently: the old URL now lives somewhere else
    [HttpGet("old-ok")]
    public IActionResult OldUrl() => RedirectPermanent("/api/codes/ok");

    // ===== 4xx client errors (notes §5.3) =====

    // 400 Bad Request: automatic from [ApiController] when RegisterRequest's attributes fail.
    // 409 Conflict: the request is fine, but the email already exists.
    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        if (_emails.Contains(request.Email))
        {
            return Conflict(new { error = $"{request.Email} is already registered" });
        }
        _emails.Add(request.Email);
        return Created($"/api/codes/users/{request.Email}", new { request.Email });
    }

    // 401 Unauthorized: "I don't know who you are"
    [HttpGet("me")]
    public IActionResult Me()
    {
        string? user = Request.Headers["X-User"];
        if (string.IsNullOrEmpty(user))
        {
            return Unauthorized();
        }
        return Ok(new { user });
    }

    // 401 → 403 → 204: who are you? → are you allowed? → done
    [HttpDelete("admin/users/{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        string? user = Request.Headers["X-User"];
        string? role = Request.Headers["X-Role"];
        if (string.IsNullOrEmpty(user))
        {
            return Unauthorized();                       // 401: no (valid) identity
        }
        if (role != "admin")
        {
            return StatusCode(Microsoft.AspNetCore.Http.StatusCodes.Status403Forbidden);   // 403. Not Forbid(): notes §5.5
        }
        return NoContent();                               // 204
    }

    // 404 Not Found: no item with this id
    [HttpGet("items/{id:int}")]
    public IActionResult GetItem(int id) => id == 7 ? Ok(new { id = 7, name = "New item" }) : NotFound();

    // 422 Unprocessable Entity: valid request, but it breaks a business rule
    [HttpPatch("tasks/{id:int}/close")]
    public IActionResult CloseTask(int id)
    {
        if (!_taskClosed.TryGetValue(id, out bool closed))
        {
            return NotFound();
        }
        if (closed)
        {
            return UnprocessableEntity(new { error = $"Task {id} is already closed" });
        }
        _taskClosed[id] = true;
        return Ok(new { id, closed = true });
    }

    // ===== 5xx server errors (notes §5.4) =====

    // 500: an unhandled exception. You never write "return 500"; the framework turns the crash into 500.
    [HttpGet("crash")]
    public IActionResult Crash() => throw new InvalidOperationException("Database connection lost");
}
