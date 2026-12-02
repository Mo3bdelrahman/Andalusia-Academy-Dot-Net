namespace Session07.Assignment.Models;

// Given: a small task model. Add what you need.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; }

    // TODO 1b: add a Priority property.
    // BONUS: add a Tags property of type Tag.
}
