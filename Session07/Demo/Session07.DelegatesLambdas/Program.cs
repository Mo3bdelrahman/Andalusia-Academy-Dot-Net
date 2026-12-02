// Session 07 · Demo 5 · Delegates & Lambdas  (notes §7)
// Run: dotnet run --project Session07.DelegatesLambdas

using Session07.DelegatesLambdas.Delegates;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 · Delegates & Lambdas ===\n");

// ===== 7.1 Delegates (notes §7.1) =====
Console.WriteLine("--- 7.1 A variable that holds a method ---");
MathOperation op = Add;                    // no () : we store the method, not call it
Console.WriteLine($"op = Add;      op(3, 4) = {op(3, 4)}");
op = Multiply;
Console.WriteLine($"op = Multiply; op(3, 4) = {op(3, 4)}");

// Pass behaviour as a parameter:
Console.WriteLine($"Calculate(10, 5, Add)      = {Calculate(10, 5, Add)}");
Console.WriteLine($"Calculate(10, 5, Multiply) = {Calculate(10, 5, Multiply)}");
// op = Console.WriteLine;  → error CS0123: No overload for 'WriteLine' matches delegate 'MathOperation'
Console.WriteLine();

// ===== 7.2 Built-in delegate types (notes §7.2) =====
Console.WriteLine("--- 7.2 Action, Func, Predicate ---");
Action sayHi = () => Console.WriteLine("Action             → hi");
Action<string> greet = name => Console.WriteLine($"Action<string>     → hello, {name}");
Func<int> dice = () => 4;
Func<int, int> square = x => x * x;
Func<int, int, int> add = (a, b) => a + b;     // last type = the return type
Predicate<int> isEven = n => n % 2 == 0;

sayHi();
greet("Sara");
Console.WriteLine($"Func<int>          → {dice()}");
Console.WriteLine($"Func<int, int>     → square(5) = {square(5)}");
Console.WriteLine($"Func<int,int,int>  → add(3, 4) = {add(3, 4)}");
Console.WriteLine($"Predicate<int>     → isEven(4) = {isEven(4)}");
Console.WriteLine();

// ===== 7.3 Lambda expressions (notes §7.3) =====
Console.WriteLine("--- 7.3 Lambda forms ---");
Func<int, int> expression = x => x * 2;                 // expression lambda
Func<int, string> statement = x =>                      // statement lambda: { } and return
{
    string size = x > 10 ? "big" : "small";
    return $"{x} is {size}";
};
Console.WriteLine($"x => x * 2         → {expression(21)}");
Console.WriteLine($"x => {{ ... }}       → {statement(15)}");

// A lambda can use variables from outside it (a "closure"):
int counter = 0;
Action increment = () => counter++;
increment();
increment();
Console.WriteLine($"closure counter    → {counter}");
Console.WriteLine();

// ===== 7.4 Lambdas with collections (notes §7.4) =====
Console.WriteLine("--- 7.4 LINQ preview ---");
var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
var evens = numbers.Where(n => n % 2 == 0);
var squares = numbers.Select(n => n * n);
int first = numbers.FirstOrDefault(n => n > 5);
int none = numbers.FirstOrDefault(n => n > 50);
Console.WriteLine($"Where(even)              = {string.Join(", ", evens)}");
Console.WriteLine($"Select(n * n)            = {string.Join(", ", squares)}");
Console.WriteLine($"FirstOrDefault(n > 5)    = {first}");
Console.WriteLine($"FirstOrDefault(n > 50)   = {none}   ← not found gives 0, not null ⚠️");
Console.WriteLine($"Any(n > 9)               = {numbers.Any(n => n > 9)}");
Console.WriteLine($"Count(n > 7)             = {numbers.Count(n => n > 7)}");
Console.WriteLine($"Where(IsOdd) method group= {string.Join(", ", numbers.Where(IsOdd))}");

var words = new List<string> { "banana", "apple", "kiwi" };
words.Sort((a, b) => a.Length.CompareTo(b.Length));
Console.WriteLine($"Sort by length           = {string.Join(", ", words)}");
Console.WriteLine($"OrderBy(w => w)          = {string.Join(", ", words.OrderBy(w => w))}");
Console.WriteLine($"List.FindAll(Predicate)  = {string.Join(", ", numbers.FindAll(isEven))}");
Console.WriteLine();

// Deferred execution: Where runs when you loop, not when you write it.
Console.WriteLine("--- 7.4 Deferred execution ---");
var big = numbers.Where(n => n > 8);
Console.WriteLine($"before Add(11)           = {string.Join(", ", big)}");
numbers.Add(11);
Console.WriteLine($"after  Add(11)           = {string.Join(", ", big)}   ← same query, new result");
var snapshot = numbers.Where(n => n > 8).ToList();      // ToList runs it now
numbers.Add(12);
Console.WriteLine($"ToList() snapshot        = {string.Join(", ", snapshot)}   ← 12 not included");

Console.WriteLine("\nDone. Next: Session07.AsyncAwait");

static int Add(int a, int b) => a + b;
static int Multiply(int a, int b) => a * b;
static bool IsOdd(int n) => n % 2 != 0;

// The third parameter is a method.
static int Calculate(int a, int b, MathOperation operation) => operation(a, b);
