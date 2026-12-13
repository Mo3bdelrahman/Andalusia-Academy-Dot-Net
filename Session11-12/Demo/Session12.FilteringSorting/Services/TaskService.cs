using System.Linq.Expressions;
using Session12.FilteringSorting.Data;
using Session12.FilteringSorting.Models;

namespace Session12.FilteringSorting.Services;

public class TaskService
{
    private readonly List<TaskItem> _tasks = SeedData.Tasks();

    // ===== 11.4 The sort whitelist (notes §11.4) =====
    // Expression<…>, not Func<…>: it keeps the query an IQueryable (the deck's Func version doesn't compile).
    // OrdinalIgnoreCase: ?sortBy=Title and ?sortBy=title both work.
    private static readonly Dictionary<string, Expression<Func<TaskItem, object>>> AllowedSort =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["title"] = t => t.Title,
            ["createdAt"] = t => t.CreatedAt,
            ["isCompleted"] = t => t.IsCompleted,
        };

    public PagedResult<TaskItem> GetAll(TaskFilterParams filters)
    {
        var query = _tasks.AsQueryable();

        // ===== 11.3 Filters: each one narrows the set, all combined with AND (notes §11.3) =====
        if (!string.IsNullOrWhiteSpace(filters.Search))
            query = query.Where(t => t.Title.Contains(filters.Search, StringComparison.OrdinalIgnoreCase));

        if (filters.IsCompleted.HasValue)
            query = query.Where(t => t.IsCompleted == filters.IsCompleted.Value);

        // ===== 11.4 Sort: whitelist → fallback to createdAt, then Id as a tie-breaker =====
        var keySelector = AllowedSort.TryGetValue(filters.SortBy ?? "", out var selector)
            ? selector
            : AllowedSort["createdAt"];                       // unknown sortBy → the default, no crash
        var descending = string.Equals(filters.Order, "desc", StringComparison.OrdinalIgnoreCase);

        var sorted = descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
        query = descending ? sorted.ThenByDescending(t => t.Id) : sorted.ThenBy(t => t.Id);

        // ===== 11.5 Order matters: filter → count → sort → page (notes §11.5) =====
        var totalCount = query.Count();
        var data = query.Skip((filters.Page - 1) * filters.PageSize)
                        .Take(filters.PageSize)
                        .ToList();

        return new PagedResult<TaskItem>
        {
            Data = data,
            Page = filters.Page,
            PageSize = filters.PageSize,
            TotalCount = totalCount,
        };
    }
}
