// Session 07 · Demo 1 · Enums  (notes §3)
// Run: dotnet run --project Session07.Enums

using Session07.Enums.Models;
// .NET already has System.Threading.Tasks.TaskStatus (imported automatically).
// Without this alias: error CS0104: 'TaskStatus' is an ambiguous reference ...
using TaskStatus = Session07.Enums.Models.TaskStatus;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 · Enums ===\n");

// ===== 3.1 Defining and using an enum (notes §3.1) =====
Console.WriteLine("--- 3.1 Using an enum ---");
TaskStatus status = TaskStatus.InProgress;
Console.WriteLine($"status                 = {status}");
Console.WriteLine($"status == InProgress   = {status == TaskStatus.InProgress}");
Console.WriteLine($"all values             = {string.Join(", ", Enum.GetValues<TaskStatus>())}");
Console.WriteLine($"Priority.Critical      = {Priority.Critical} ({(int)Priority.Critical})");
// status = "Done";  → error CS0029: Cannot implicitly convert type 'string' to 'TaskStatus'
Console.WriteLine();

// ===== 3.2 switch expression on an enum (notes §3.2) =====
Console.WriteLine("--- 3.2 switch expression ---");
foreach (TaskStatus s in Enum.GetValues<TaskStatus>())
{
    Console.WriteLine($"{s,-10} → {Label(s)}");
}
Console.WriteLine();

// ===== 3.3 Conversions (notes §3.3) =====
Console.WriteLine("--- 3.3 int ↔ enum ---");
int number = (int)TaskStatus.InProgress;
TaskStatus fromInt = (TaskStatus)2;
TaskStatus outOfRange = (TaskStatus)99;   // no error: any int fits!
Console.WriteLine($"(int)InProgress        = {number}");
Console.WriteLine($"(TaskStatus)2          = {fromInt}");
Console.WriteLine($"(TaskStatus)99         = {outOfRange}   IsDefined: {Enum.IsDefined(outOfRange)} ⚠️");
Console.WriteLine();

Console.WriteLine("--- 3.3 string ↔ enum ---");
Console.WriteLine($"Completed.ToString()   = \"{TaskStatus.Completed}\"");
Console.WriteLine($"Parse(\"Completed\")     = {Enum.Parse<TaskStatus>("Completed")}");
try
{
    Enum.Parse<TaskStatus>("Done");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Parse(\"Done\")          = ❌ {ex.Message}");
}

string[] inputs = { "Completed", "Invalid", "completed", "1", "99" };
foreach (string input in inputs)
{
    bool ok = Enum.TryParse(input, out TaskStatus parsed);
    bool valid = ok && Enum.IsDefined(parsed);
    Console.WriteLine($"TryParse(\"{input}\"){new string(' ', 10 - input.Length)} = {ok,-5} → {parsed,-10} defined: {valid}");
}
bool okIgnore = Enum.TryParse("completed", ignoreCase: true, out TaskStatus ignored);
Console.WriteLine($"TryParse(ignoreCase)   = {okIgnore,-5} → {ignored}");
Console.WriteLine();

// ===== 3.4 [Flags] enums (notes §3.4) =====
Console.WriteLine("--- 3.4 [Flags] ---");
Permissions userPerms = Permissions.Read | Permissions.Write;     // combine with |
Console.WriteLine($"Read | Write           = {userPerms} ({(int)userPerms})");
Console.WriteLine($"HasFlag(Write)         = {userPerms.HasFlag(Permissions.Write)}");
Console.WriteLine($"HasFlag(Delete)        = {userPerms.HasFlag(Permissions.Delete)}");
Console.WriteLine($"(perms & Write) != 0   = {(userPerms & Permissions.Write) != 0}   ← same check, with bits");
Console.WriteLine($"HasFlag(None)          = {userPerms.HasFlag(Permissions.None)}   ← always true ⚠️");

userPerms |= Permissions.Delete;                                 // add a flag
Console.WriteLine($"after |= Delete        = {userPerms} ({(int)userPerms})");
userPerms &= ~Permissions.Write;                                 // remove a flag
Console.WriteLine($"after &= ~Write        = {userPerms} ({(int)userPerms})");

Console.WriteLine("\nDone. Next: Session07.Generics");

// Every case covered, plus _ for values outside the named ones (like 99).
static string Label(TaskStatus s) => s switch
{
    TaskStatus.Pending => "Not started",
    TaskStatus.InProgress => "In progress",
    TaskStatus.Completed => "Done",
    TaskStatus.Cancelled => "Cancelled",
    _ => "Unknown"
};
