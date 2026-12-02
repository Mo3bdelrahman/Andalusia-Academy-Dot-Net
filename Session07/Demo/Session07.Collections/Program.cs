// Session 07 · Demo 3 · Collections  (notes §5)
// Run: dotnet run --project Session07.Collections

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 · Collections ===\n");

// ===== 5.1 List<T> (notes §5.1) =====
Console.WriteLine("--- 5.1 List<T> step by step ---");
var fruits = new List<string> { "apple", "banana" };
Show("start", fruits);
fruits.Add("cherry");            Show("Add(\"cherry\")", fruits);
fruits.Insert(1, "avocado");     Show("Insert(1, \"avocado\")", fruits);
fruits.Remove("banana");         Show("Remove(\"banana\")", fruits);
fruits.RemoveAt(0);              Show("RemoveAt(0)", fruits);
Console.WriteLine($"{"Count",-22} = {fruits.Count}");
Console.WriteLine($"{"Contains(\"cherry\")",-22} = {fruits.Contains("cherry")}");
Console.WriteLine($"{"fruits[0]",-22} = {fruits[0]}");
Console.WriteLine($"{"IndexOf(\"cherry\")",-22} = {fruits.IndexOf("cherry")}");
fruits.Add("blueberry");
fruits.Sort();                   Show("Add + Sort()", fruits);

// 🆕 Collection expression (C# 12)
List<string> more = ["kiwi", .. fruits];
Show("[\"kiwi\", .. fruits]", more);
try
{
    Console.WriteLine(fruits[10]);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine($"{"fruits[10]",-22} = ❌ ArgumentOutOfRangeException");
}
Console.WriteLine();

// ===== 5.2 Dictionary<TKey, TValue> (notes §5.2) =====
Console.WriteLine("--- 5.2 Dictionary<string, int> ---");
var scores = new Dictionary<string, int>
{
    { "Alice", 95 },
    { "Bob", 82 }
};
scores["Carol"] = 91;            // add a new key
scores["Bob"] = 85;              // existing key: overwrite
foreach (var (name, score) in scores)
{
    Console.WriteLine($"  {name,-6} {score}");
}

bool found = scores.TryGetValue("Bob", out int bobScore);
Console.WriteLine($"{"TryGetValue(\"Bob\")",-22} = {found}, {bobScore}");
bool missing = scores.TryGetValue("Zed", out int zedScore);
Console.WriteLine($"{"TryGetValue(\"Zed\")",-22} = {missing}, {zedScore}");
Console.WriteLine($"{"ContainsKey(\"Alice\")",-22} = {scores.ContainsKey("Alice")}");
Console.WriteLine($"{"GetValueOrDefault",-22} = {scores.GetValueOrDefault("Zed", -1)}  (fallback -1)");

try
{
    int x = scores["Unknown"];
    Console.WriteLine(x);
}
catch (KeyNotFoundException ex)
{
    Console.WriteLine($"{"scores[\"Unknown\"]",-22} = ❌ {ex.Message}");
}
try
{
    scores.Add("Alice", 100);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"{"Add(\"Alice\", 100)",-22} = ❌ {ex.Message}");
}
Console.WriteLine($"{"Keys",-22} = {string.Join(", ", scores.Keys)}");
Console.WriteLine();

// ===== 5.3 HashSet<T> (notes §5.3) =====
Console.WriteLine("--- 5.3 HashSet<T> ---");
var tags = new HashSet<string> { "csharp", "dotnet" };
bool addedAgain = tags.Add("csharp");          // duplicate: ignored
bool addedNew = tags.Add("api");
Console.WriteLine($"{"Add(\"csharp\")",-22} = {addedAgain}  (already there)");
Console.WriteLine($"{"Add(\"api\")",-22} = {addedNew}");
Console.WriteLine($"{"Contains(\"dotnet\")",-22} = {tags.Contains("dotnet")}");
Console.WriteLine($"{"Count",-22} = {tags.Count}");

var visitors = new List<string> { "ali", "sara", "ali", "omar", "sara" };
var unique = new HashSet<string>(visitors);    // removes duplicates
Console.WriteLine($"{"unique visitors",-22} = {unique.Count} of {visitors.Count}");
Console.WriteLine();

// ===== 5.4 Queue<T> and Stack<T> (notes §5.4) =====
Console.WriteLine("--- 5.4 Queue<T>: first in, first out ---");
var queue = new Queue<string>();
queue.Enqueue("order 1");
queue.Enqueue("order 2");
queue.Enqueue("order 3");
Console.WriteLine($"{"Peek()",-22} = {queue.Peek()}");
Console.WriteLine($"{"Dequeue()",-22} = {queue.Dequeue()}");
Console.WriteLine($"{"left",-22} = {string.Join(", ", queue)}");

Console.WriteLine("--- 5.4 Stack<T>: last in, first out ---");
var stack = new Stack<string>();
stack.Push("page A");
stack.Push("page B");
stack.Push("page C");
Console.WriteLine($"{"Peek()",-22} = {stack.Peek()}");
Console.WriteLine($"{"Pop()",-22} = {stack.Pop()}");
Console.WriteLine($"{"left",-22} = {string.Join(", ", stack)}");
Console.WriteLine();

// ===== 5.5 IEnumerable<T> parameters (notes §5.5) =====
Console.WriteLine("--- 5.5 One method for any collection ---");
PrintAll("List", new List<string> { "a", "b" });
PrintAll("array", new string[] { "x", "y" });
PrintAll("HashSet", tags);
PrintAll("Queue", queue);

Console.WriteLine("\nDone. Next: Session07.ExtensionMethods");

static void Show(string step, List<string> list) =>
    Console.WriteLine($"{step,-22} → [{string.Join(", ", list)}]");

static void PrintAll(string label, IEnumerable<string> items) =>
    Console.WriteLine($"{label,-8}: {string.Join(" ", items)}");
