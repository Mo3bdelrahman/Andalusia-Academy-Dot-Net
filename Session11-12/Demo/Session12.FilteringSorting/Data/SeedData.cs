using Session12.FilteringSorting.Models;

namespace Session12.FilteringSorting.Data;

// The same 47 tasks as Session12.Pagination.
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
