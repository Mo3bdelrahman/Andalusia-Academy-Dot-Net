namespace Session07.AsyncAwait.Services;

public record TaskItem(int Id, string Title);

// Pretends to be a database: every call waits a little, like real I/O.
public class TaskService
{
    private readonly List<TaskItem> _tasks =
    [
        new TaskItem(1, "Write notes"),
        new TaskItem(2, "Record demo")
    ];

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        await Task.Delay(200);   // simulated database wait
        return _tasks.FirstOrDefault(t => t.Id == id);
    }
}
