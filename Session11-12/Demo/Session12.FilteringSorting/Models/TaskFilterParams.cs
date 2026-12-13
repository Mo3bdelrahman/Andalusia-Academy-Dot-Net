namespace Session12.FilteringSorting.Models;

// ===== 11.2 One model for paging + filters + sorting (notes §11.2) =====
// Every property is optional: null = "no filter". [FromQuery] fills it from the query string.
public class TaskFilterParams : PaginationParams
{
    public string? Search { get; set; }               // ?search=meeting
    public bool? IsCompleted { get; set; }            // ?isCompleted=false   (bool? so "absent" ≠ "false")
    public string? SortBy { get; set; } = "createdAt";   // ?sortBy=title
    public string? Order { get; set; } = "asc";          // ?order=desc
}
