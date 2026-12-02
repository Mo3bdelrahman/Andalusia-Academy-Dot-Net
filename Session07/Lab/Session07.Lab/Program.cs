// Session 07 · LAB (starter) · Task Management with Session 07 features  (notes §12)
// Run: dotnet run --project Session07.Lab
// Build the TODOs in Models, Repositories and Extensions, then use them here.
// Stuck? See Session07.Enums, Generics, ExtensionMethods and DelegatesLambdas in the Demo solution.

using Session07.Lab.Extensions;
using Session07.Lab.Models;
using Session07.Lab.Repositories;
// .NET has its own System.Threading.Tasks.TaskStatus: this alias picks ours (notes §3.1).
using TaskStatus = Session07.Lab.Models.TaskStatus;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 Lab · Tasks ===\n");

// TODO 4a: create a Repository<TaskItem> and Add a few tasks with different statuses.
// HINT: var repo = new Repository<TaskItem>();  repo.Add(new TaskItem { Id = 1, Title = "...", Status = ... });

// TODO 4b: use FilterByPredicate to get only the Completed tasks.
// HINT: repo.GetAll().FilterByPredicate(t => t.Status == TaskStatus.Completed)

// TODO 4c: write a Func<TaskItem, string> that formats one task as a one-line summary,
//          apply it with Select, and print every line.
// HINT: Func<TaskItem, string> format = t => $"#{t.Id} {t.Title} [{t.Status}]";
//       foreach (string line in repo.GetAll().Select(format)) ...
Console.WriteLine("TODO: build the repository, filter, and print the summaries");

Console.WriteLine("\nDone.");
