namespace Session12.Pagination.Models;

// ===== 9.1 PaginationParams: the server decides the limits (notes §9.1) =====
// The deck's class, plus a lower limit: page ≥ 1 and 1 ≤ pageSize ≤ 100.
public class PaginationParams
{
    private const int MaxPageSize = 100;
    private int _page = 1;
    private int _pageSize = 20;

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }
}

// The deck's class exactly as on the slide, to compare (GET /api/tasks/deck).
public class DeckPaginationParams
{
    private const int MaxPageSize = 100;
    private int _pageSize = 20;
    public int Page { get; set; } = 1;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}
