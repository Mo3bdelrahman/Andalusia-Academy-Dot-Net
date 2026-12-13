namespace Session10.GlobalExceptionMiddleware.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public bool IsPinned { get; set; }                // pinned tasks can't be deleted (→ 403)
}

public record RenameRequest(string Title);
