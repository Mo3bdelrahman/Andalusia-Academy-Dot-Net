using Session08.TaskManagerApi.Models.Entities;

namespace Session08.TaskManagerApi.Services.Interfaces;

// Business logic: no HTTP, no database details (notes §5.1).
public interface ITaskService
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(int id);
    TaskItem Create(TaskItem task);
}
