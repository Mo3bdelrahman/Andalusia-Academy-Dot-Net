// Session 06 · Demo 1 · Polymorphism  (notes §3)
// Run: dotnet run --project Session06.Polymorphism

using Session06.Polymorphism.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 06 · Polymorphism ===\n");

// ===== 3.1 Two forms of polymorphism (notes §3.1) =====
Console.WriteLine("--- 3.1 Compile time: overloading ---");
Console.WriteLine(Formatter.Show(5));        // compiler picks Show(int)
Console.WriteLine(Formatter.Show(2.5));      // compiler picks Show(double)
Console.WriteLine(Formatter.Show("hi"));     // compiler picks Show(string)
Console.WriteLine();

// ===== 3.2 Runtime polymorphism in action (notes §3.2) =====
Console.WriteLine("--- 3.2 Run time: overriding ---");
Shape[] shapes = { new Circle(5), new Rectangle(3, 4), new Shape() };

foreach (Shape s in shapes)
{
    // Same call, different method: the real object decides.
    Console.WriteLine($"{s.GetType().Name,-10} Area() = {s.Area():F2}");
}
Console.WriteLine();

// ===== 3.3 Type checking with is (notes §3.3) =====
Console.WriteLine("--- 3.3 is ---");
Shape shape = new Circle(5);

Console.WriteLine($"shape is Shape     → {shape is Shape}");
Console.WriteLine($"shape is Circle    → {shape is Circle}");
Console.WriteLine($"shape is Rectangle → {shape is Rectangle}");

// Check and convert in one step: c is a Circle variable.
if (shape is Circle c)
{
    Console.WriteLine($"Radius: {c.Radius}");
}

// shape.Radius → error CS1061: 'Shape' does not contain a definition for 'Radius'
Console.WriteLine();

// ===== 3.4 Safe casting with as (notes §3.4) =====
Console.WriteLine("--- 3.4 as vs a cast ---");
Circle? circle = shape as Circle;            // works: a Circle
Rectangle? rect = shape as Rectangle;        // fails: null, no exception
Console.WriteLine($"shape as Circle    → {(circle is null ? "null" : $"Circle, radius {circle.Radius}")}");
Console.WriteLine($"shape as Rectangle → {(rect is null ? "null" : "Rectangle")}");

try
{
    Rectangle r = (Rectangle)shape;          // a cast throws when it fails
    Console.WriteLine(r.Width);
}
catch (InvalidCastException ex)
{
    Console.WriteLine($"(Rectangle)shape   → ❌ InvalidCastException: {ex.Message}");
}
// int n = shape as int;  → error CS0077: The as operator must be used with a reference type or nullable type
Console.WriteLine();

// ===== 3.5 Switching on the type (notes §3.5) =====
Console.WriteLine("--- 3.5 switch on the type ---");
Shape?[] mixed = { new Circle(1), new Rectangle(2, 2), new Rectangle(2, 5), new Shape(), null };

foreach (Shape? s in mixed)
{
    string text = s switch
    {
        Circle ci => $"circle, radius {ci.Radius}",
        Rectangle { Width: var w, Height: var h } when w == h => $"square, side {w}",
        Rectangle re => $"rectangle {re.Width} x {re.Height}",
        null => "nothing (null)",
        _ => "some other shape"
    };
    Console.WriteLine(text);
}

Console.WriteLine("\nDone. Next: Session06.AbstractClasses");
