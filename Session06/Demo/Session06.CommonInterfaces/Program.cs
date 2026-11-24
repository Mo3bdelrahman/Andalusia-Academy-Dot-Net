// Session 06 · Demo 5 · Common .NET Interfaces  (notes §7)
// Run: dotnet run --project Session06.CommonInterfaces

using Session06.CommonInterfaces.IO;
using Session06.CommonInterfaces.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 06 · Common .NET Interfaces ===\n");

// ===== 7.1 IComparable<T> (notes §7.1) =====
Console.WriteLine("--- 7.1 CompareTo results ---");
Console.WriteLine($"3.5.CompareTo(2.9) → {3.5.CompareTo(2.9),2}   (positive: 3.5 goes after)");
Console.WriteLine($"2.9.CompareTo(3.5) → {2.9.CompareTo(3.5),2}   (negative: 2.9 goes first)");
Console.WriteLine($"3.0.CompareTo(3.0) → {3.0.CompareTo(3.0),2}   (zero: same place)");
Console.WriteLine();

Console.WriteLine("--- 7.1 Sort() uses CompareTo ---");
var students = new List<Student>
{
    new Student { Name = "Alice", GPA = 3.5 },
    new Student { Name = "Bob", GPA = 2.9 },
    new Student { Name = "Carol", GPA = 3.9 }
};
Console.WriteLine($"Before: {string.Join(", ", students)}");
students.Sort();
Console.WriteLine($"After:  {string.Join(", ", students)}");

Student[] array = students.ToArray();
Array.Reverse(array);
Array.Sort(array);   // arrays use it too
Console.WriteLine($"Array:  {string.Join(", ", array)}");

var courses = new List<Course> { new Course { Title = "C#" }, new Course { Title = "SQL" } };
try
{
    courses.Sort();   // Course has no CompareTo
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"courses.Sort() → ❌ {ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine();

// ===== 7.2 IDisposable & using (notes §7.2) =====
Console.WriteLine("--- 7.2 using statement ---");
string path = Path.Combine(Path.GetTempPath(), "session06-log.txt");

using (var writer = new FileWriter(path))
{
    writer.Write("Hello");
    Console.WriteLine("  wrote   Hello");
}   // Dispose() runs here
Console.WriteLine($"  file now holds: {File.ReadAllText(path).Trim()}");
Console.WriteLine();

Console.WriteLine("--- 7.2 Dispose runs even after an exception ---");
try
{
    using (var writer = new FileWriter(path))
    {
        writer.Write("Second");
        throw new InvalidOperationException("something broke");
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  caught  {ex.Message} (the file was already closed)");
}
Console.WriteLine();

Console.WriteLine("--- 7.2 🆕 using declaration ---");
WriteWithDeclaration(path);
File.Delete(path);
Console.WriteLine();

// ===== 7.3 IEnumerable<T> (notes §7.3) =====
Console.WriteLine("--- 7.3 One method, any collection ---");
int[] numbersArray = { 1, 2, 3 };
List<int> numbersList = new List<int> { 4, 5, 6 };
Queue<int> numbersQueue = new Queue<int>(new[] { 7, 8, 9 });
Console.WriteLine($"Total(array) = {Total(numbersArray)}");
Console.WriteLine($"Total(list)  = {Total(numbersList)}");
Console.WriteLine($"Total(queue) = {Total(numbersQueue)}");
Console.WriteLine();

Console.WriteLine("--- 7.3 Returning IEnumerable<T> ---");
IEnumerable<string> names = GetTopNames(students);
foreach (string name in names)
{
    Console.WriteLine($"  {name}");
}
// names.Add("Dan");  → error CS1061: 'IEnumerable<string>' does not contain a definition for 'Add'

Console.WriteLine("\nDone. Next: Session06.CommonMistakes");

// Accepts arrays, lists, queues... anything that can be looped over.
static int Total(IEnumerable<int> numbers)
{
    int sum = 0;
    foreach (int n in numbers)
    {
        sum += n;
    }
    return sum;
}

// Callers can only loop over the result: we may change the list type later.
static IEnumerable<string> GetTopNames(List<Student> all)
{
    var result = new List<string>();
    foreach (Student s in all)
    {
        if (s.GPA >= 3.5)
        {
            result.Add(s.Name);
        }
    }
    return result;
}

static void WriteWithDeclaration(string path)
{
    using var writer = new FileWriter(path);   // no braces: Dispose() runs at the end of the method
    writer.Write("Third");
    Console.WriteLine("  wrote   Third (end of method next)");
}
