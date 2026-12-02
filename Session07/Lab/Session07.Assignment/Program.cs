// Session 07 · ASSIGNMENT (starter) · In-memory Task Tracker  (notes §13)
// Run: dotnet run --project Session07.Assignment
// Build the TODOs in Models, Repositories, Extensions and Services, then use them here.

using Session07.Assignment.Extensions;
using Session07.Assignment.Models;
using Session07.Assignment.Repositories;
using Session07.Assignment.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 Assignment · Task Tracker ===\n");

// TODO 5: load the starting tasks with await (top-level code can use await directly).
// HINT: var tasks = await TaskLoader.LoadTasksAsync();

// TODO 2: put them in a Repository<TaskItem>, then try FindAll with a lambda.

// TODO 3: call your extension methods, e.g. repo.GetAll().Completed().ByPriority()

// TODO 4: Func<TaskItem, string> summary = t => ...;  print every line from .Select(summary)

// BONUS: filter by tags with your Tag flags.
Console.WriteLine("TODO: load, store, filter, sort and print the tasks");

Console.WriteLine("\nDone.");
