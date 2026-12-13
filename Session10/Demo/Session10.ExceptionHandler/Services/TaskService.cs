using Session10.ExceptionHandler.Exceptions;

namespace Session10.ExceptionHandler.Services;

public record TaskItem(int Id, string Title, bool IsCompleted);

public interface ITaskService
{
    TaskItem GetById(int id);
    TaskItem Complete(int id);
    TaskItem Create(string title);
    void Crash();
}

// Kept short: the same rules as Session10.GlobalExceptionMiddleware, data in a list.
public class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks =
    [
        new(1, "Read the course rules", true),
        new(2, "Try IExceptionHandler", false),
    ];
    private readonly Lock _lock = new();

    public TaskItem GetById(int id) =>
        _tasks.FirstOrDefault(t => t.Id == id)
        ?? throw new NotFoundException($"Task with ID {id} was not found.");

    public TaskItem Complete(int id)
    {
        lock (_lock)
        {
            var task = GetById(id);
            if (task.IsCompleted)
                throw new BusinessRuleException($"Task {id} is already completed.");
            var done = task with { IsCompleted = true };
            _tasks[_tasks.IndexOf(task)] = done;
            return done;
        }
    }

    public TaskItem Create(string title)
    {
        lock (_lock)
        {
            if (_tasks.Any(t => t.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
                throw new ConflictException($"A task called '{title}' already exists.");
            var task = new TaskItem(_tasks.Max(t => t.Id) + 1, title, false);
            _tasks.Add(task);
            return task;
        }
    }

    public void Crash() => throw new InvalidOperationException("Server=prod-db-01;Password=Secr3t! is unreachable");
}
