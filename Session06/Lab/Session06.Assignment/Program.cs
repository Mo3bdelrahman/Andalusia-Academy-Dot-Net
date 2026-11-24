// Session 06 · ASSIGNMENT (starter) · Shape Rendering System  (notes §12)
// Run: dotnet run --project Session06.Assignment
// Build the types in the Shapes folder, then use them here.
// Stuck? See Session06.AbstractClasses and Session06.AbstractVsInterface in the Demo solution.

using Session06.Assignment.Shapes;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 06 Assignment · Shapes ===\n");

// TODO 4a: store several shapes in a Shape[].
// HINT: Shape[] shapes = { new Circle(...), new Rectangle(...) };

// TODO 4b: loop over the array, calling Describe() and Draw() on each shape.
// HINT: Describe() is on Shape. Draw() is on IDrawable: if (shape is IDrawable d) d.Draw();  (notes §3.3)
Console.WriteLine("TODO: create the shapes, then Describe() and Draw() each one");

// TODO 5: add a Triangle to the array. The loop above must not change.

// BONUS: static void ScaleAll(IEnumerable<IResizable> items, double factor) { ... }

Console.WriteLine("\nDone.");
