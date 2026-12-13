using Session10.CommonMistakes.Exceptions;

namespace Session10.CommonMistakes.Services;

public record TaskItem(int Id, string Title);

public class TaskService
{
    private readonly List<TaskItem> _tasks = [new(1, "Read the notes"), new(2, "Fix the mistakes")];

    // ❌ A plain Exception: nobody can tell "not found" from "the database is down".
    public TaskItem GetByIdWrong(int id) =>
        _tasks.FirstOrDefault(t => t.Id == id) ?? throw new Exception($"Task {id} does not exist.");

    // ✅ A domain exception: its TYPE says what happened.
    public TaskItem GetById(int id) =>
        _tasks.FirstOrDefault(t => t.Id == id) ?? throw new NotFoundException($"Task with ID {id} was not found.");

    // Simulates the database going down. The message contains a secret.
    public IEnumerable<TaskItem> GetAllFromDatabase() =>
        throw new InvalidOperationException("Timeout connecting to Server=prod-db-01;User=sa;Password=Secr3t!");
}
