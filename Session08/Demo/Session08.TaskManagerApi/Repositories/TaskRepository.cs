using Session08.TaskManagerApi.Models.Entities;
using Session08.TaskManagerApi.Repositories.Interfaces;

namespace Session08.TaskManagerApi.Repositories;

// In-memory storage for now (notes §7.2). EF Core and a real database replace it in Session 14.
public class TaskRepository : ITaskRepository
{
    // static: the repository is Scoped (a new object per request), so the list must outlive it (notes §6.3).
    private static readonly List<TaskItem> _tasks =
    [
        new() { Id = 1, Title = "Install the .NET 10 SDK", IsCompleted = true,  CreatedAt = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc) },
        new() { Id = 2, Title = "Create the Web API",      IsCompleted = false, CreatedAt = new DateTime(2026, 1, 6, 9, 0, 0, DateTimeKind.Utc) },
        new() { Id = 3, Title = "Test it in Postman",      IsCompleted = false, CreatedAt = new DateTime(2026, 1, 7, 9, 0, 0, DateTimeKind.Utc) },
    ];
    private static readonly Lock _lock = new();   // two requests can add at the same time

    public IEnumerable<TaskItem> GetAll() => _tasks;

    public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public TaskItem Add(TaskItem task)
    {
        lock (_lock)
        {
            task.Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
            _tasks.Add(task);
            return task;
        }
    }
}
