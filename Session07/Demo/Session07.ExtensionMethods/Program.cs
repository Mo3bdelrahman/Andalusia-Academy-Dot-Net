// Session 07 · Demo 4 · Extension Methods  (notes §6)
// Run: dotnet run --project Session07.ExtensionMethods

using Session07.ExtensionMethods.Extensions;   // without it, the extensions aren't visible

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 · Extension Methods ===\n");

// ===== 6.1 Writing and calling an extension method (notes §6.1) =====
Console.WriteLine("--- 6.1 Called like an instance method ---");
string title = "This is a very long title";
Console.WriteLine($"title.Truncate(20)              = \"{title.Truncate(20)}\"");
Console.WriteLine($"title.Truncate(50)              = \"{title.Truncate(50)}\"");
// It's really a static method call:
Console.WriteLine($"StringExtensions.Truncate(...)  = \"{StringExtensions.Truncate(title, 20)}\"");

string? nothing = null;
Console.WriteLine($"nothing.IsNullOrEmpty()         = {nothing.IsNullOrEmpty()}   ← works on null");
Console.WriteLine($"\"hi\".IsNullOrEmpty()            = {"hi".IsNullOrEmpty()}");
Console.WriteLine();

// ===== 6.2 Extensions on IEnumerable<T> (notes §6.2) =====
Console.WriteLine("--- 6.2 Generic extensions work on every collection ---");
int[] numbers = { 3, 1, 2 };
var names = new List<string> { "Alice", "Bob" };
var empty = new HashSet<int>();
Console.WriteLine($"numbers.ToCommaList()           = {numbers.ToCommaList()}");
Console.WriteLine($"names.ToCommaList()             = {names.ToCommaList()}");
Console.WriteLine($"empty.IsEmpty()                 = {empty.IsEmpty()}");

// LINQ's Where is an extension method too: these two lines are the same call.
var a = numbers.Where(n => n > 1);
var b = Enumerable.Where(numbers, n => n > 1);
Console.WriteLine($"numbers.Where(n => n > 1)       = {a.ToCommaList()}");
Console.WriteLine($"Enumerable.Where(numbers, ...)  = {b.ToCommaList()}");
Console.WriteLine();

// ===== 6.3 🆕 C# 14 extension members (notes §6.3) =====
Console.WriteLine("--- 6.3 C# 14: extension properties and static members ---");
Console.WriteLine($"title.WordCount                 = {title.WordCount}");
Console.WriteLine($"\"Ada Lovelace\".Initials()       = {"Ada Lovelace".Initials()}");
Console.WriteLine($"string.IsBlank(\"   \")           = {string.IsBlank("   ")}");

Console.WriteLine("\nDone. Next: Session07.DelegatesLambdas");
