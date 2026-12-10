using Session09.HttpMethods.Models;

namespace Session09.HttpMethods.Services;

// In-memory data, kept in the service to stay short (Session 08 §5 puts it in a repository).
public class TaskService : ITaskService
{
    private static readonly List<TaskItem> _tasks =
    [
        new() { Id = 1, Title = "Learn HTTP methods", Description = "GET, POST, PUT, PATCH, DELETE", IsCompleted = true },
        new() { Id = 2, Title = "Learn status codes", Description = "2xx, 3xx, 4xx, 5xx",            IsCompleted = false },
    ];
    private static readonly Lock _lock = new();

    public IEnumerable<TaskItem> GetAll(bool? isCompleted) =>
        isCompleted is null ? _tasks : _tasks.Where(t => t.IsCompleted == isCompleted);

    public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public TaskItem Create(TaskItem task)
    {
        lock (_lock)
        {
            task.Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;   // the SERVER picks the id
            _tasks.Add(task);
            return task;
        }
    }

    // PUT: replace EVERY field with what the client sent. Fields not sent get their default value.
    public TaskItem? Replace(int id, TaskItem task)
    {
        TaskItem? existing = GetById(id);
        if (existing is null)
        {
            return null;
        }
        existing.Title = task.Title;
        existing.Description = task.Description;
        existing.IsCompleted = task.IsCompleted;
        return existing;
    }

    // PATCH: change ONLY the fields that were sent.
    public TaskItem? Update(int id, TaskPatch patch)
    {
        TaskItem? existing = GetById(id);
        if (existing is null)
        {
            return null;
        }
        if (patch.Title is not null) existing.Title = patch.Title;
        if (patch.Description is not null) existing.Description = patch.Description;
        if (patch.IsCompleted is not null) existing.IsCompleted = patch.IsCompleted.Value;
        return existing;
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            return _tasks.RemoveAll(t => t.Id == id) > 0;
        }
    }
}
