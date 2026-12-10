namespace Session09.HttpMethods.Models;

// Three editable fields, so PUT (replace all) and PATCH (change some) look different (notes §3.4).
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
