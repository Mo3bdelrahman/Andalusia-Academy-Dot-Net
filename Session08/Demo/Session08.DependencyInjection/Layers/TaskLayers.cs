namespace Session08.DependencyInjection.Layers;

// The three layers from notes §5, cut down to one method each so the DI wiring is easy to see.

public interface ITaskRepository
{
    string[] GetTitles();
}

public class TaskRepository : ITaskRepository
{
    public string[] GetTitles() => ["Learn DI", "Build the API"];
}

// A second implementation: a "test double" with fixed data (notes §6.3).
public class FakeTaskRepository : ITaskRepository
{
    public string[] GetTitles() => ["FAKE task for a unit test"];
}

public interface ITaskService
{
    string[] GetAll();
}

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)        // asks for an interface, never calls new
    {
        _repository = repository;
    }

    public string RepositoryType => _repository.GetType().Name;

    public string[] GetAll() => _repository.GetTitles();
}

// Stands in for a controller: needs ITaskService.
public class TasksController
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    public string Describe() =>
        $"TasksController → {_taskService.GetType().Name} → {((TaskService)_taskService).RepositoryType}";

    public string[] GetAll() => _taskService.GetAll();
}

// ❌ Without DI: the class creates its own dependency (notes §6.1).
public class TightTaskService
{
    private readonly TaskRepository _repository = new TaskRepository();   // welded to one concrete class

    public string[] GetAll() => _repository.GetTitles();
}
