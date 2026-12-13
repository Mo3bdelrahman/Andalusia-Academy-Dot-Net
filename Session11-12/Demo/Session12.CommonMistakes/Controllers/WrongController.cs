using Microsoft.AspNetCore.Mvc;
using Session12.CommonMistakes.Models;
using Session12.CommonMistakes.Services;

namespace Session12.CommonMistakes.Controllers;

// ❌ Every action here makes one of the mistakes from notes §13.
[ApiController]
[Route("api/wrong/tasks")]
public class WrongController(TaskService service) : ControllerBase
{
    // ❌ 1: an unbounded list: every row, every time.
    [HttpGet]
    public IActionResult GetAll() => Ok(service.Tasks);

    // ❌ 2: no maximum: ?pageSize=1000000 is accepted.
    [HttpGet("no-cap")]
    public IActionResult NoCap([FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(service.Tasks.Skip((page - 1) * pageSize).Take(pageSize));

    // ❌ 3: counting AFTER Skip/Take: totalCount is the page size, not the total.
    [HttpGet("count-after-page")]
    public IActionResult CountAfterPage([FromQuery] PaginationParams p)
    {
        var page = service.Tasks.Skip((p.Page - 1) * p.PageSize).Take(p.PageSize).ToList();
        return Ok(new PagedResult<TaskItem> { Data = page, Page = p.Page, PageSize = p.PageSize, TotalCount = page.Count });
    }

    // ❌ 4: sorting AFTER Skip/Take: only the 5 items on this page get sorted.
    [HttpGet("sort-after-page")]
    public IActionResult SortAfterPage([FromQuery] PaginationParams p) =>
        Ok(service.Tasks.Skip((p.Page - 1) * p.PageSize).Take(p.PageSize).OrderByDescending(t => t.CreatedAt));

    // ❌ 5: sorting by whatever property name the client sends (reflection, no whitelist).
    [HttpGet("any-sort")]
    public IActionResult AnySort([FromQuery] string sortBy = "Id") =>
        Ok(service.Tasks
            .OrderByDescending(t => typeof(TaskItem).GetProperty(sortBy)!.GetValue(t))
            .Take(3));

    // ❌ 6: a non-nullable bool filter: no parameter = false = completed tasks silently hidden.
    [HttpGet("bool-filter")]
    public IActionResult BoolFilter([FromQuery] bool isCompleted)
    {
        var matches = service.Tasks.Where(t => t.IsCompleted == isCompleted).ToList();
        return Ok(new { totalCount = matches.Count });
    }
}
