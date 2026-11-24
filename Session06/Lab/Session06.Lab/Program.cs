// Session 06 · LAB (starter) · IPrintable  (notes §11)
// Run: dotnet run --project Session06.Lab
// Build IPrintable, Book and Movie in the Models folder, then use them here.
// Stuck? See Session06.Interfaces in the Demo solution.

using Session06.Lab.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 06 Lab · IPrintable ===\n");

// TODO 4a: create a List<IPrintable> with several books and movies.
// HINT: List<IPrintable> items = new List<IPrintable> { new Book { ... }, new Movie { ... } };

// TODO 4b: loop over the list and call Print() on each item.
// HINT: the loop only knows IPrintable; each object's own Print() runs (notes §5.4).
Console.WriteLine("TODO: create the items and print each one");

Console.WriteLine("\nDone.");
