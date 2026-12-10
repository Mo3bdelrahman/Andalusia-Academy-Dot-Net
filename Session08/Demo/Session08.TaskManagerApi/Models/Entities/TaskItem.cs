namespace Session08.TaskManagerApi.Models.Entities;

// The "database model" (notes §5.4). Replaced by an EF Core entity in Session 14.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
