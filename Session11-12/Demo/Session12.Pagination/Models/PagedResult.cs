namespace Session12.Pagination.Models;

// ===== 9.2 PagedResult<T>: the data + everything a client needs to build "next / previous" (notes §9.2) =====
public class PagedResult<T>
{
    public IEnumerable<T> Data { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}

// ===== 10.3 The cursor version: no page numbers, no totals, just "where to continue" (notes §10.3) =====
public class CursorPage<T>
{
    public IEnumerable<T> Data { get; set; } = [];
    public int PageSize { get; set; }
    public string? NextCursor { get; set; }
    public bool HasNextPage => NextCursor is not null;
}
