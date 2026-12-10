using Session08.TaskManagerApi.Models.Entities;

namespace Session08.TaskManagerApi.Repositories.Interfaces;

// Data access only: no business rules, no HTTP (notes §5.1).
public interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(int id);
    TaskItem Add(TaskItem task);
}
