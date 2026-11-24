// Session 06 · Demo 6 · Common Mistakes  (notes §9)
// Run: dotnet run --project Session06.CommonMistakes
// Each mistake: ❌ wrong, then ✅ right. Small types are at the bottom of the file.

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 06 · Common Mistakes ===\n");

// ----- 1. new on an abstract class -----
// ❌ var s = new Shape();
//    error CS0144: Cannot create an instance of the abstract type or interface 'Shape'
Console.WriteLine("1. new on an abstract class");
Shape first = new Circle(2);
Console.WriteLine($"   ✅ create a derived class: Shape first = new Circle(2) → area {first.Area():F2}");
Console.WriteLine();

// ----- 2. Forgetting an abstract member -----
// ❌ public class Blob : Shape { }
//    error CS0534: 'Blob' does not implement inherited abstract member 'Shape.Area()'
Console.WriteLine("2. A derived class that forgets an abstract member");
Console.WriteLine("   ✅ override every abstract member: public override double Area() => ...");
Console.WriteLine();

// ----- 3. Forgetting an interface member, or making it private -----
// ❌ public class Half : IPrintable { }
//    error CS0535: 'Half' does not implement interface member 'IPrintable.Print()'
// ❌ public class Hidden : IPrintable { void Print() { } }
//    error CS0737: 'Hidden' does not implement interface member 'IPrintable.Print()'. 'Hidden.Print()' cannot implement an interface member because it is not public.
Console.WriteLine("3. Missing or non-public interface member");
IPrintable doc = new Document();
Console.Write("   ✅ public void Print() → ");
doc.Print();
Console.WriteLine();

// ----- 4. Casting without checking -----
Console.WriteLine("4. A cast without checking the type");
Shape unknown = new Square(3);
try
{
    Circle c = (Circle)unknown;
    Console.WriteLine(c.Radius);
}
catch (InvalidCastException)
{
    Console.WriteLine("   ❌ (Circle)unknown → InvalidCastException");
}
if (unknown is Circle safe)
{
    Console.WriteLine($"   radius {safe.Radius}");
}
else
{
    Console.WriteLine("   ✅ if (unknown is Circle safe) → false, no crash");
}
Console.WriteLine();

// ----- 5. Using the result of as without a null check -----
Console.WriteLine("5. Using the result of 'as' without a null check");
Circle? maybe = unknown as Circle;
try
{
#pragma warning disable CS8602   // on purpose: shows the crash the warning is about
    Console.WriteLine(maybe.Radius);
#pragma warning restore CS8602
}
catch (NullReferenceException)
{
    Console.WriteLine("   ❌ maybe.Radius when maybe is null → NullReferenceException (warning CS8602)");
}
Console.WriteLine($"   ✅ maybe?.Radius ?? 0 → {maybe?.Radius ?? 0}, or use 'is'");
Console.WriteLine();

// ----- 6. Calling a derived member through a base variable -----
// ❌ unknown.Side
//    error CS1061: 'Shape' does not contain a definition for 'Side' ...
Console.WriteLine("6. A derived-only member through a base variable");
if (unknown is Square sq)
{
    Console.WriteLine($"   ✅ check with 'is' first: side {sq.Side}");
}
Console.WriteLine();

// ----- 7. Fields in an interface -----
// ❌ public interface ICounter { int count; }
//    error CS0525: Interfaces cannot contain instance fields
Console.WriteLine("7. A field in an interface");
Console.WriteLine("   ✅ declare a property: int Count { get; }, and keep the field in the class");
Console.WriteLine();

// ----- 8. Calling a default interface method on the class -----
// ❌ new Document().Header();
//    error CS1061: 'Document' does not contain a definition for 'Header' ...
Console.WriteLine("8. A default interface method through the class type");
IPrintable viaInterface = new Document();
Console.WriteLine($"   ✅ through the interface: {viaInterface.Header()}");
Console.WriteLine();

// ----- 9. Wrong nullability in CompareTo -----
// ❌ public int CompareTo(Student other)
//    warning CS8767: Nullability of reference types in type of parameter 'other' ... doesn't match implicitly implemented member 'int IComparable<Student>.CompareTo(Student? other)'
Console.WriteLine("9. CompareTo(Student other) without ?");
Console.WriteLine("   ✅ public int CompareTo(Student? other), and handle null");
Console.WriteLine();

// ----- 10. Sorting a type that has no order -----
Console.WriteLine("10. Sort() on a type without IComparable<T>");
var plain = new List<Document> { new Document(), new Document() };
try
{
    plain.Sort();
}
catch (InvalidOperationException)
{
    Console.WriteLine("   ❌ List<Document>.Sort() → InvalidOperationException: Failed to compare two elements in the array.");
}
var ranked = new List<Student> { new Student("Bob", 2.9), new Student("Alice", 3.5) };
ranked.Sort();
Console.WriteLine($"   ✅ implement IComparable<T>: {ranked[0].Name}, {ranked[1].Name}");
Console.WriteLine();

// ----- 11. Forgetting to Dispose -----
Console.WriteLine("11. Forgetting to Dispose a writer");
string path = Path.Combine(Path.GetTempPath(), "session06-mistake.txt");
var leaky = new StreamWriter(path);
leaky.Write("lost?");
Console.WriteLine($"   ❌ no Dispose → text not flushed yet: \"{ReadShared(path)}\"");
leaky.Dispose();
using (var writer = new StreamWriter(path))
{
    writer.Write("saved");
}
Console.WriteLine($"   ✅ using (...) {{ }} → \"{File.ReadAllText(path)}\"");
File.Delete(path);
Console.WriteLine();

// ----- 12. An abstract class for a capability -----
// ❌ class Car : Vehicle, Exportable   (Exportable is an abstract class)
//    error CS1721: Class 'Car' cannot have multiple base classes: 'Vehicle' and 'Exportable'
Console.WriteLine("12. An abstract class used for a CAN-DO capability");
Console.WriteLine("   ✅ make the capability an interface: class Car : Vehicle, IExportable");

Console.WriteLine("\nDone. Session 06 demos complete.");

// Reads a file that another writer still has open.
static string ReadShared(string path)
{
    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
    using var reader = new StreamReader(stream);
    return reader.ReadToEnd();
}

public abstract class Shape
{
    public abstract double Area();
}

public class Circle : Shape
{
    public double Radius { get; }
    public Circle(double radius) => Radius = radius;
    public override double Area() => Math.PI * Radius * Radius;
}

public class Square : Shape
{
    public double Side { get; }
    public Square(double side) => Side = side;
    public override double Area() => Side * Side;
}

public interface IPrintable
{
    void Print();
    string Header() => "=== printed ===";   // default method
}

public class Document : IPrintable
{
    public void Print() => Console.WriteLine("Document printed");
}

public class Student : IComparable<Student>
{
    public string Name { get; }
    public double GPA { get; }
    public Student(string name, double gpa)
    {
        Name = name;
        GPA = gpa;
    }
    public int CompareTo(Student? other) => other is null ? 1 : GPA.CompareTo(other.GPA);
}
