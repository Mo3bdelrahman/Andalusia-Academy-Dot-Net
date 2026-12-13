using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Session12.CommonMistakes.Models;
using Session12.CommonMistakes.Services;

namespace Session12.CommonMistakes.Controllers;

// ✅ The same features done right.
[ApiController]
[Route("api/right/tasks")]
public class RightController(TaskService service) : ControllerBase
{
    private static readonly Dictionary<string, Expression<Func<TaskItem, object>>> AllowedSort =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["title"] = t => t.Title,
            ["createdAt"] = t => t.CreatedAt,
        };

    // ✅ 1–4: a default page, a capped page size, count before paging, sort before paging.
    [HttpGet]
    public IActionResult GetAll([FromQuery] PaginationParams p, [FromQuery] string? sortBy, [FromQuery] string? order)
    {
        var query = service.Tasks.AsQueryable();

        // ✅ 5: whitelist; unknown names fall back to createdAt.
        var key = AllowedSort.GetValueOrDefault(sortBy ?? "", AllowedSort["createdAt"]);
        query = string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderByDescending(key).ThenByDescending(t => t.Id)
            : query.OrderBy(key).ThenBy(t => t.Id);

        var total = query.Count();
        var data = query.Skip((p.Page - 1) * p.PageSize).Take(p.PageSize).ToList();
        return Ok(new PagedResult<TaskItem> { Data = data, Page = p.Page, PageSize = p.PageSize, TotalCount = total });
    }

    // ✅ 6: bool? — no parameter = no filter.
    [HttpGet("bool-filter")]
    public IActionResult BoolFilter([FromQuery] bool? isCompleted)
    {
        var matches = service.Tasks.Where(t => isCompleted == null || t.IsCompleted == isCompleted).ToList();
        return Ok(new { totalCount = matches.Count });
    }
}
