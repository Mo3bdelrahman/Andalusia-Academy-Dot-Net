// Session 07 · Demo 2 · Generics  (notes §4)
// Run: dotnet run --project Session07.Generics

using System.Text;
using Session07.Generics.Models;

Console.OutputEncoding = Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 · Generics ===\n");

// ===== 4.1 The problem generics solve (notes §4.1) =====
Console.WriteLine("--- 4.1 Without generics: object + casts ---");
var objBox = new ObjectBox(42);            // the int is boxed into an object
int back = (int)objBox.Value;              // you must cast it back
Console.WriteLine($"(int)objBox.Value      = {back}");
try
{
    string wrong = (string)objBox.Value;   // compiles, fails at runtime
    Console.WriteLine(wrong);
}
catch (InvalidCastException)
{
    Console.WriteLine("(string)objBox.Value   = ❌ InvalidCastException at runtime");
}

var box = new Box<int>(42);
int value = box.Value;                     // no cast needed
Console.WriteLine($"box.Value (Box<int>)   = {value}   ✅ no cast");
// string s = box.Value;  → error CS0029: Cannot implicitly convert type 'int' to 'string'
Console.WriteLine();

// ===== 4.2 Generic methods (notes §4.2) =====
Console.WriteLine("--- 4.2 Generic method Duplicate<T> ---");
int[] doubled = Duplicate(new[] { 1, 2, 3 });          // T = int (inferred)
string[] names = Duplicate(new[] { "Alice", "Bob" });  // T = string (inferred)
double[] halves = Duplicate<double>(new[] { 0.5 });    // T written explicitly
Console.WriteLine($"Duplicate(ints)        = {string.Join(", ", doubled)}");
Console.WriteLine($"Duplicate(strings)     = {string.Join(", ", names)}");
Console.WriteLine($"Duplicate<double>      = {string.Join(", ", halves)}");
Console.WriteLine();

// ===== 4.3 Generic classes (notes §4.3) =====
Console.WriteLine("--- 4.3 Generic classes ---");
var intBox = new Box<int>(42);
var strBox = new Box<string>("hello");
Console.WriteLine($"intBox                 = {intBox}");
Console.WriteLine($"strBox                 = {strBox}");
Console.WriteLine($"same type?             = {intBox.GetType() == strBox.GetType()}");
var pair = new Pair<string, int>("Alice", 95);
Console.WriteLine($"Pair<string, int>      = {pair}");
Console.WriteLine();

// ===== 4.4 Constraints (notes §4.4) =====
Console.WriteLine("--- 4.4 where T : IComparable<T> ---");
Console.WriteLine($"Max(3, 7)              = {Max(3, 7)}");
Console.WriteLine($"Max(\"apple\", \"banana\") = {Max("apple", "banana")}");
Console.WriteLine($"Max(2.5, 1.5)          = {Max(2.5, 1.5)}");
// Max(new object(), new object());
//   error CS0311: The type 'object' cannot be used as type parameter 'T' ... There is no implicit reference conversion from 'object' to 'System.IComparable<object>'.
Console.WriteLine();

Console.WriteLine("--- 4.4 where T : class, new() ---");
StringBuilder sb = CreateInstance<StringBuilder>();
Console.WriteLine($"CreateInstance<StringBuilder>() → {sb.GetType().Name}, length {sb.Length}");
// CreateInstance<int>();     → error CS0452: The type 'int' must be a reference type ...
Console.WriteLine();

Console.WriteLine("--- 4.4 where T : IHasId ---");
var users = new List<User> { new() { Id = 1, Name = "Alice" }, new() { Id = 2, Name = "Bob" } };
var products = new List<Product> { new() { Id = 7, Title = "Laptop" } };
Console.WriteLine($"FindById(users, 2)     = {FindById(users, 2)}");
Console.WriteLine($"FindById(products, 7)  = {FindById(products, 7)}");
Console.WriteLine($"FindById(users, 99)    = {FindById(users, 99)?.ToString() ?? "null (not found)"}");
Console.WriteLine();

// ===== 4.5 default(T) (notes §4.5) =====
Console.WriteLine("--- 4.5 default(T) ---");
Console.WriteLine($"default(int)           = {DefaultOf<int>()}");
Console.WriteLine($"default(bool)          = {DefaultOf<bool>()}");
Console.WriteLine($"default(string)        = {DefaultOf<string>() ?? "null"}");

Console.WriteLine("\nDone. Next: Session07.Collections");

// One method, any element type.
static T[] Duplicate<T>(T[] items)
{
    T[] result = new T[items.Length * 2];
    items.CopyTo(result, 0);
    items.CopyTo(result, items.Length);
    return result;
}

// The constraint lets us call CompareTo on T.
static T Max<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) > 0 ? a : b;

// new() lets us write new T().
static T CreateInstance<T>() where T : class, new() => new T();

// The interface constraint lets us read item.Id.
static T? FindById<T>(IEnumerable<T> items, int id) where T : class, IHasId
{
    foreach (T item in items)
    {
        if (item.Id == id)
        {
            return item;
        }
    }
    return null;
}

static T? DefaultOf<T>() => default;
