namespace Session07.ExtensionMethods.Extensions;

// Extension methods: a static class + "this" before the first parameter.
public static class StringExtensions
{
    // string? so it can be called safely on a null string.
    public static bool IsNullOrEmpty(this string? value) => string.IsNullOrEmpty(value);

    public static string Truncate(this string value, int maxLength)
    {
        if (value.Length <= maxLength)
        {
            return value;
        }
        return value[..maxLength].TrimEnd() + "...";   // TrimEnd: no space before "..."
    }
}
