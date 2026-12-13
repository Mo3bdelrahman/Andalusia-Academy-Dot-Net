using Session10.GlobalExceptionMiddleware.Models;

namespace Session10.GlobalExceptionMiddleware.Repositories;

public interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(int id);
    bool TitleExists(string title, int exceptId);
    void Remove(TaskItem task);
}

// In-memory data, like Session 08. Restart the API to reset it.
public class TaskRepository : ITaskRepository
{
    private static readonly List<TaskItem> _tasks =
    [
        new() { Id = 1, Title = "Read the course rules", IsCompleted = true, IsPinned = true },
        new() { Id = 2, Title = "Add error handling",    IsCompleted = false },
        new() { Id = 3, Title = "Test it in Postman",    IsCompleted = false },
    ];

    public IEnumerable<TaskItem> GetAll() => _tasks;

    public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public bool TitleExists(string title, int exceptId) =>
        _tasks.Any(t => t.Id != exceptId && t.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

    public void Remove(TaskItem task) => _tasks.Remove(task);
}
