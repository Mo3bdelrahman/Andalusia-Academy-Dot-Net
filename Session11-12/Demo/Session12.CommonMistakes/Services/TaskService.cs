using Session12.CommonMistakes.Models;

namespace Session12.CommonMistakes.Services;

public class TaskService
{
    public List<TaskItem> Tasks { get; } =
        Enumerable.Range(1, 47)
            .Select(i => new TaskItem
            {
                Id = i,
                Title = $"Task {i}",
                IsCompleted = i % 3 == 0,
                CreatedAt = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc).AddHours(i),
                InternalNote = i == 13 ? "fire the contractor" : "",
            })
            .ToList();
}
