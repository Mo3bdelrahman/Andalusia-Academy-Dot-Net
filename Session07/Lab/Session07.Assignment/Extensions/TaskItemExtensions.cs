namespace Session07.Assignment.Extensions;

// TODO 3: at least two extension methods on IEnumerable<TaskItem> (notes §6)
//   e.g. Completed(this IEnumerable<TaskItem> tasks)        → only finished tasks
//        ByPriority(this IEnumerable<TaskItem> tasks)       → sorted, highest priority first
// HINT: OrderByDescending(t => t.Priority) sorts by the enum's number.
// BONUS: WithAnyTag(this IEnumerable<TaskItem> tasks, Tag tags) using HasFlag or (t.Tags & tags) != 0
public static class TaskItemExtensions
{
}
