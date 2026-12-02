namespace Session07.Lab.Models;

// Given: a small task model to work with.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";

    // TODO 1b: add a Status property of type TaskStatus (default: Pending).
}
