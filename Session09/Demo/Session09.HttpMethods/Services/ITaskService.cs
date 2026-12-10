using Session09.HttpMethods.Models;

namespace Session09.HttpMethods.Services;

public interface ITaskService
{
    IEnumerable<TaskItem> GetAll(bool? isCompleted);
    TaskItem? GetById(int id);
    TaskItem Create(TaskItem task);
    TaskItem? Replace(int id, TaskItem task);     // PUT
    TaskItem? Update(int id, TaskPatch patch);    // PATCH
    bool Delete(int id);                          // DELETE
}
