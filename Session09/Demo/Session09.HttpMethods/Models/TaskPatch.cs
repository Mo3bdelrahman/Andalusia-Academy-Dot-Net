namespace Session09.HttpMethods.Models;

// PATCH body: every field is optional. null = "not sent, leave it as it is" (notes §3.4).
public class TaskPatch
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public bool? IsCompleted { get; set; }
}
