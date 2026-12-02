namespace Session07.ExtensionMethods.Extensions;

// Generic extension methods on IEnumerable<T>: they work on every collection.
public static class EnumerableExtensions
{
    public static string ToCommaList<T>(this IEnumerable<T> items) => string.Join(", ", items);

    public static bool IsEmpty<T>(this IEnumerable<T> items) => !items.Any();
}
