// Session 06 · Demo 4 · Abstract Class vs Interface  (notes §6)
// Run: dotnet run --project Session06.AbstractVsInterface

using Session06.AbstractVsInterface.Logging;
using Session06.AbstractVsInterface.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 06 · Abstract Class vs Interface ===\n");

// ===== 6.2 IS-A: an abstract class with shared state (notes §6.2) =====
Console.WriteLine("--- 6.2 IS-A: Animal (abstract class) ---");
Animal[] animals = { new Dog("Rex"), new Cat("Tom") };
foreach (Animal a in animals)
{
    Console.WriteLine(a.Describe());   // Name and Describe() come from Animal
}
Console.WriteLine();

// ===== 6.2 CAN-DO: an interface across unrelated types (notes §6.2) =====
Console.WriteLine("--- 6.2 CAN-DO: IJsonExportable (interface) ---");
IJsonExportable[] exportables = { new Dog("Rex"), new Car("Corolla") };   // a Dog and a Car together
foreach (IJsonExportable e in exportables)
{
    Console.WriteLine($"{e.GetType().Name,-4} → {e.ToJson()}");
}
// IJsonExportable x = new Cat("Tom");
//   error CS0266: Cannot implicitly convert type 'Cat' to 'IJsonExportable'. An explicit conversion exists (are you missing a cast?)
Console.WriteLine();

// Ask an object whether it has the capability:
Console.WriteLine("--- Which animals can export? ---");
foreach (Animal a in animals)
{
    string result = a is IJsonExportable ex ? ex.ToJson() : "can't export";
    Console.WriteLine($"{a.Name,-4} → {result}");
}
Console.WriteLine();

// ===== 6.3 Using both: ILogger + BaseLogger (notes §6.3) =====
Console.WriteLine("--- 6.3 Interface for callers, abstract class for shared code ---");
var memory = new MemoryLogger();
ILogger[] loggers = { new ConsoleLogger(), memory };

foreach (ILogger logger in loggers)
{
    logger.Log("info", "Order 42 created");   // callers only know ILogger
}
Console.WriteLine($"  memory holds {memory.Lines.Count} line: {memory.Lines[0]}");

Console.WriteLine("\nDone. Next: Session06.CommonInterfaces");
