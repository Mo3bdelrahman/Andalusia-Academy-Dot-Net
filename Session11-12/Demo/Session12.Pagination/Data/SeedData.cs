using Session12.Pagination.Models;

namespace Session12.Pagination.Data;

// 47 tasks, like the deck's example. Id 47 is the newest.
public static class SeedData
{
    private static readonly string[] Titles =
    [
        "Team meeting notes", "Fix login bug", "Write unit tests", "Plan sprint meeting",
        "Update README", "Review pull request", "Client meeting prep", "Deploy to staging",
    ];

    public static List<TaskItem> Tasks() =>
        Enumerable.Range(1, 47)
            .Select(i => new TaskItem
            {
                Id = i,
                Title = $"{Titles[(i - 1) % Titles.Length]} #{i}",
                IsCompleted = i % 3 == 0,
                CreatedAt = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc).AddHours(i),
            })
            .ToList();
}
