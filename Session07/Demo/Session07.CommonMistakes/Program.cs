// Session 07 · Demo 7 · Common Mistakes  (notes §10)
// Run: dotnet run --project Session07.CommonMistakes
// Each mistake: ❌ wrong, then ✅ right. Small types are at the bottom of the file.

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 · Common Mistakes ===\n");

// ----- 1. Naming an enum TaskStatus inside a namespace -----
// ❌ namespace App.Models; public enum TaskStatus { ... }   then   using App.Models;  TaskStatus s;
//    error CS0104: 'TaskStatus' is an ambiguous reference between 'App.Models.TaskStatus' and 'System.Threading.Tasks.TaskStatus'
Console.WriteLine("1. An enum called TaskStatus in a namespace");
Console.WriteLine("   ✅ add an alias: using TaskStatus = App.Models.TaskStatus;  (or pick another name)");
Console.WriteLine();

// ----- 2. Trusting any int (or TryParse) to give a real enum value -----
Console.WriteLine("2. Assuming a converted enum value is valid");
Level fromInt = (Level)42;
bool parsed = Enum.TryParse("7", out Level fromText);
Console.WriteLine($"   ❌ (Level)42 → {fromInt}; TryParse(\"7\") → {parsed}, {fromText}");
Console.WriteLine($"   ✅ Enum.IsDefined((Level)42) → {Enum.IsDefined(fromInt)}");
Console.WriteLine();

// ----- 3. Enum.Parse on user input -----
Console.WriteLine("3. Enum.Parse on text from a user");
try
{
    Enum.Parse<Level>("Hgh");
}
catch (ArgumentException)
{
    Console.WriteLine("   ❌ Enum.Parse(\"Hgh\") → ArgumentException");
}
Console.WriteLine($"   ✅ Enum.TryParse(\"Hgh\") → {Enum.TryParse("Hgh", out Level _)}, no exception");
Console.WriteLine();

// ----- 4. [Flags] values that aren't powers of 2 -----
Console.WriteLine("4. [Flags] with 1, 2, 3 instead of 1, 2, 4");
Console.WriteLine($"   ❌ BadPerms.Delete.HasFlag(Read) → {BadPerms.Delete.HasFlag(BadPerms.Read)}   (3 = 1 + 2)");
Console.WriteLine($"   ✅ GoodPerms.Delete.HasFlag(Read) → {GoodPerms.Delete.HasFlag(GoodPerms.Read)}");
Console.WriteLine();

// ----- 5. HasFlag(None) -----
Console.WriteLine("5. Checking HasFlag(None)");
GoodPerms nothing = GoodPerms.None;
Console.WriteLine($"   ❌ GoodPerms.Read.HasFlag(None) → {GoodPerms.Read.HasFlag(GoodPerms.None)}   (always true)");
Console.WriteLine($"   ✅ perms == GoodPerms.None → {nothing == GoodPerms.None}");
Console.WriteLine();

// ----- 6. Reading a missing dictionary key -----
Console.WriteLine("6. dict[key] for a key that may not exist");
var stock = new Dictionary<string, int> { ["pen"] = 10 };
try
{
    Console.WriteLine(stock["book"]);
}
catch (KeyNotFoundException)
{
    Console.WriteLine("   ❌ stock[\"book\"] → KeyNotFoundException");
}
Console.WriteLine($"   ✅ TryGetValue → {stock.TryGetValue("book", out int qty)}, {qty}");
Console.WriteLine();

// ----- 7. Add with a key that already exists -----
Console.WriteLine("7. dict.Add for a key that already exists");
try
{
    stock.Add("pen", 5);
}
catch (ArgumentException)
{
    Console.WriteLine("   ❌ stock.Add(\"pen\", 5) → ArgumentException");
}
stock["pen"] = 5;
Console.WriteLine($"   ✅ stock[\"pen\"] = 5 overwrites → {stock["pen"]}");
Console.WriteLine();

// ----- 8. Changing a list inside foreach -----
Console.WriteLine("8. Removing items inside foreach");
var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
try
{
    foreach (int n in numbers)
    {
        if (n % 2 == 0)
        {
            numbers.Remove(n);
        }
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"   ❌ {ex.Message}");
}
numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
int removed = numbers.RemoveAll(n => n % 2 == 0);
Console.WriteLine($"   ✅ RemoveAll(n => n % 2 == 0) → removed {removed}, left {string.Join(", ", numbers)}");
Console.WriteLine();

// ----- 9. Expecting FirstOrDefault to return null for numbers -----
Console.WriteLine("9. FirstOrDefault on a List<int> when nothing matches");
var ages = new List<int> { 0, 25, 31 };
Console.WriteLine($"   ❌ FirstOrDefault(a => a > 90) → {ages.FirstOrDefault(a => a > 90)}   (looks like a real 0!)");
Console.WriteLine($"   ✅ Any(a => a > 90) → {ages.Any(a => a > 90)}, or FirstOrDefault(a => a > 90, -1) → {ages.FirstOrDefault(a => a > 90, -1)}");
Console.WriteLine();

// ----- 10. Extension method without its using -----
// ❌ title.Truncate(20) without "using MyApp.Extensions;"
//    error CS1061: 'string' does not contain a definition for 'Truncate' ...
Console.WriteLine("10. Calling an extension method without its namespace");
Console.WriteLine("   ✅ add the using for the namespace of the static class");
Console.WriteLine();

// ----- 11. Comparing T values with > -----
// ❌ static T Bigger<T>(T a, T b) => a > b ? a : b;
//    error CS0019: Operator '>' cannot be applied to operands of type 'T' and 'T'
Console.WriteLine("11. Using > on a generic T");
Console.WriteLine($"   ✅ where T : IComparable<T> and a.CompareTo(b) → Bigger(3, 8) = {Bigger(3, 8)}");
Console.WriteLine();

// ----- 12. await in a method that isn't async -----
// ❌ static int Load() { await Task.Delay(10); return 1; }
//    error CS4032: The 'await' operator can only be used within an async method. ...
Console.WriteLine("12. await without async");
Console.WriteLine($"   ✅ static async Task<int> LoadAsync() → {await LoadAsync()}");
Console.WriteLine();

// ----- 13. Not awaiting a Task -----
// ❌ SaveAsync();   warning CS4014: Because this call is not awaited, execution of the current method continues ...
Console.WriteLine("13. Forgetting await");
_ = FailAsync();                        // fire and forget: the exception is silently lost
await Task.Delay(100);
Console.WriteLine("   ❌ FailAsync() without await → its exception was never seen");
try
{
    await FailAsync();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"   ✅ await FailAsync() → caught: {ex.Message}");
}
Console.WriteLine();

// ----- 14. async void, .Result and .Wait() -----
// ❌ async void Save() { ... }   → exceptions crash the app; callers can't await or catch
// ❌ var data = LoadAsync().Result;  → blocks a thread while waiting
Console.WriteLine("14. async void, .Result, .Wait()");
Console.WriteLine("   ✅ return Task / Task<T>, and await it all the way up");

Console.WriteLine("\nDone. Session 07 demos complete.");

static T Bigger<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) > 0 ? a : b;

static async Task<int> LoadAsync()
{
    await Task.Delay(10);
    return 1;
}

static async Task FailAsync()
{
    await Task.Delay(10);
    throw new InvalidOperationException("save failed");
}

enum Level { Low, Medium, High }

[Flags]
enum BadPerms { None = 0, Read = 1, Write = 2, Delete = 3 }

[Flags]
enum GoodPerms { None = 0, Read = 1, Write = 2, Delete = 4 }
