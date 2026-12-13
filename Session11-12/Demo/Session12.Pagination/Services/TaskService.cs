using System.Text;
using Session12.Pagination.Data;
using Session12.Pagination.Models;

namespace Session12.Pagination.Services;

public class TaskService
{
    private readonly List<TaskItem> _tasks = SeedData.Tasks();
    private readonly Lock _lock = new();

    // Newest first. Id breaks ties, so the order is always the same (notes §9.4).
    private IQueryable<TaskItem> NewestFirst() =>
        _tasks.AsQueryable().OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);

    // ===== 9.3 Offset pagination: Count, then Skip/Take (notes §9.3) =====
    public PagedResult<TaskItem> GetPage(PaginationParams p)
    {
        lock (_lock)
        {
            var query = NewestFirst();
            var totalCount = query.Count();                 // BEFORE Skip/Take: the whole set
            var data = query.Skip((p.Page - 1) * p.PageSize)
                            .Take(p.PageSize)
                            .ToList();
            return new PagedResult<TaskItem> { Data = data, Page = p.Page, PageSize = p.PageSize, TotalCount = totalCount };
        }
    }

    // The deck's PaginationParams, unchanged: try pageSize=0 or page=0 (notes §9.1).
    public PagedResult<TaskItem> GetPageDeck(DeckPaginationParams p)
    {
        lock (_lock)
        {
            var query = NewestFirst();
            var totalCount = query.Count();
            var data = query.Skip((p.Page - 1) * p.PageSize).Take(p.PageSize).ToList();
            return new PagedResult<TaskItem> { Data = data, Page = p.Page, PageSize = p.PageSize, TotalCount = totalCount };
        }
    }

    // ===== 10.3 Cursor (keyset) pagination (notes §10.3) =====
    // The cursor remembers the LAST id the client saw. "Give me the ones older than that."
    public CursorPage<TaskItem> GetAfterCursor(int? lastId, int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        lock (_lock)
        {
            var query = NewestFirst();
            if (lastId is not null)
            {
                query = query.Where(t => t.Id < lastId);    // WHERE id < @lastId: no OFFSET
            }

            // Ask for one extra item: if it exists, there is a next page.
            var items = query.Take(pageSize + 1).ToList();
            var page = items.Take(pageSize).ToList();
            return new CursorPage<TaskItem>
            {
                Data = page,
                PageSize = pageSize,
                NextCursor = items.Count > pageSize ? EncodeCursor(page[^1].Id) : null,
            };
        }
    }

    public TaskItem Create(string title)
    {
        lock (_lock)
        {
            var task = new TaskItem
            {
                Id = _tasks.Max(t => t.Id) + 1,
                Title = title,
                CreatedAt = _tasks.Max(t => t.CreatedAt).AddHours(1),   // newer than everything else
            };
            _tasks.Add(task);
            return task;
        }
    }

    // {"id":20} → base64. Opaque to the client: it just sends it back.
    private static string EncodeCursor(int id) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes($"{{\"id\":{id}}}"));

    // false = the client sent something that isn't one of our cursors.
    public static bool TryDecodeCursor(string? cursor, out int? lastId)
    {
        lastId = null;
        if (string.IsNullOrWhiteSpace(cursor))
            return true;                                    // no cursor = first page
        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
            lastId = System.Text.Json.JsonDocument.Parse(json).RootElement.GetProperty("id").GetInt32();
            return true;
        }
        catch (Exception ex) when (ex is FormatException or System.Text.Json.JsonException
                                      or KeyNotFoundException or InvalidOperationException)
        {
            return false;
        }
    }
}
