using Session10.GlobalExceptionMiddleware.Exceptions;
using Session10.GlobalExceptionMiddleware.Models;
using Session10.GlobalExceptionMiddleware.Repositories;

namespace Session10.GlobalExceptionMiddleware.Services;

public interface ITaskService
{
    IEnumerable<TaskItem> GetAll();
    TaskItem GetById(int id);                         // never null: throws instead
    TaskItem Complete(int id);
    TaskItem Rename(int id, string title);
    void Delete(int id);
    void Crash();
}

// ===== 6.2 Throw from the service layer (notes §6.2) =====
public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<TaskItem> GetAll() => _repository.GetAll();

    public TaskItem GetById(int id)
    {
        var task = _repository.GetById(id);
        if (task is null)
            throw new NotFoundException($"Task with ID {id} was not found.");   // → 404
        return task;
    }

    public TaskItem Complete(int id)
    {
        var task = GetById(id);                                                  // may throw 404
        if (task.IsCompleted)
            throw new ValidationException($"Task {id} is already completed.");   // → 422
        task.IsCompleted = true;
        return task;
    }

    public TaskItem Rename(int id, string title)
    {
        var task = GetById(id);
        if (_repository.TitleExists(title, id))
            throw new ConflictException($"Another task is already called '{title}'.");   // → 409
        task.Title = title;
        return task;
    }

    public void Delete(int id)
    {
        var task = GetById(id);
        if (task.IsPinned)
            throw new ForbiddenException($"Task {id} is pinned and can't be deleted.");  // → 403
        _repository.Remove(task);
    }

    // A bug we didn't expect: the message holds secrets that must never reach the client.
    public void Crash() =>
        throw new InvalidOperationException("Login failed for user 'sa' on Server=prod-db-01;Password=Secr3t!");   // → 500
}
