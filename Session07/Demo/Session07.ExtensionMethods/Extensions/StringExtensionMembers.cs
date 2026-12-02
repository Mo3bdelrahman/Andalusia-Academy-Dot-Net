namespace Session07.ExtensionMethods.Extensions;

// 🆕 C# 14 extension members: an extension block can also add properties and static members.
public static class StringExtensionMembers
{
    extension(string value)
    {
        public int WordCount => value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

        public string Initials() =>
            string.Concat(value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => w[0]));
    }

    extension(string)
    {
        public static bool IsBlank(string? text) => string.IsNullOrWhiteSpace(text);
    }
}
