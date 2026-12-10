using Session08.TaskManagerApi.Models.Entities;
using Session08.TaskManagerApi.Repositories.Interfaces;
using Session08.TaskManagerApi.Services.Interfaces;

namespace Session08.TaskManagerApi.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    // Constructor injection: the container passes the repository in (notes §6.5).
    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<TaskItem> GetAll() => _repository.GetAll().OrderBy(t => t.Id);

    public TaskItem? GetById(int id) => _repository.GetById(id);

    public TaskItem Create(TaskItem task)
    {
        // The "decide" part: the server, not the client, sets these values.
        task.Title = task.Title.Trim();
        task.IsCompleted = false;
        task.CreatedAt = DateTime.UtcNow;
        return _repository.Add(task);
    }
}
