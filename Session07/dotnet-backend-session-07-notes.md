# Session 07 — C# Language Features: Enums, Generics, Collections & Delegates (Study Notes)

> **Course:** Backend Development with .NET — Andalusia Academy
> **Session:** 07 · Week 4 · 2.5 hours
> **Source deck:** <https://seifmansour.com/courses/dotnet-backend/7>
> The last pure-C# session before the Web API. **Enums, generics, collections, lambdas and `async`/`await` appear in every controller, service and repository** from Session 08 onwards.

> ℹ️ **These notes use .NET 10 and C# 14.** Everything in the deck works on .NET 10, except where marked ⚠️ **Correction**. Newer syntax you can also use is marked 🆕. Every code sample here was run on the .NET 10 SDK (10.0.404).

> Diagrams are written in **Mermaid**. They render on GitHub, Azure DevOps Wiki, Notion, and in VS Code with the *Markdown Preview Mermaid Support* extension.

---

## Table of Contents

1. [Session Goals & Agenda](#1-session-goals--agenda)
2. [Before You Start](#2-before-you-start) · [Practice projects](#23-practice-projects-for-this-session)
3. [Enums](#3-enums)
4. [Generics](#4-generics)
5. [Collections](#5-collections)
6. [Extension Methods](#6-extension-methods)
7. [Delegates & Lambdas](#7-delegates--lambdas)
8. [async / await](#8-async--await)
9. [Debugging Lambdas & Async Code](#9-debugging-lambdas--async-code)
10. [Common Mistakes](#10-common-mistakes)
11. [Summary](#11-summary)
12. [Lab: Task Repository](#12-lab-task-repository)
13. [Assignment: In-memory Task Tracker](#13-assignment-in-memory-task-tracker)
14. [Before Next Session](#14-before-next-session)
15. [Links](#15-links)

---

## 1. Session Goals & Agenda

By the end of the session you should be able to:

- Use **enums** to represent fixed sets of named values.
- Write and use **generic** classes and methods with **type constraints**.
- Choose and use the correct **collection** type for a given problem.
- Write **extension methods**, **delegates**, and **lambda expressions**.
- Understand **`async`/`await`** and why every Web API method uses it.

**Where this fits:** each topic is a tool you'll use in the Task Manager API.

```mermaid
flowchart LR
    E["§3 Enums<br/>TaskStatus"] --> G["§4 Generics<br/>Repository#lt;T#gt;"]
    G --> C["§5 Collections<br/>List, Dictionary"]
    C --> X["§6 Extensions<br/>LINQ methods"]
    X --> D["§7 Lambdas<br/>t =#gt; t.Done"]
    D --> A["§8 async/await<br/>database calls"]
    A --> API["Session 08<br/>Web API"]
```

| Time | Topic | Type | Duration |
|---|---|---|---|
| 0:00 | Enums | Theory + Demo | 20 min |
| 0:20 | Generics | Theory + Demo | 25 min |
| 0:45 | Collections | Theory + Demo | 25 min |
| 1:10 | Break | — | 10 min |
| 1:20 | Extension methods | Theory + Demo | 15 min |
| 1:35 | Delegates & lambdas | Theory + Demo | 25 min |
| 2:00 | `async`/`await` | Theory + Demo | 20 min |
| 2:20 | Lab | Lab | 10 min |

---

## 2. Before You Start

### 2.1 Running the code

Same setup as before ([Session 03 §2](../Session03/dotnet-backend-session-03-notes.md#2-running-c-code-vs-2026-vs-code-or-one-file)):

| Way | How |
|---|---|
| 🆕 One file | Save as `test.cs`, then `dotnet run test.cs`. Put enums, classes and delegate types **after** the top-level code. |
| Visual Studio 2026 | Console App (.NET 10), `Ctrl+F5` |
| VS Code | `dotnet new console -n Session07`, then `dotnet run` in the terminal |

### 2.2 Top-level code comes first

In `Program.cs`, **top-level statements must come before any type declarations** (enums, classes, `delegate` types). The deck's delegate slide shows the declaration first; pasted into `Program.cs` as it is, that fails:

```text
delegate int MathOperation(int a, int b);     ← a type declaration
MathOperation op = Add;                       ← top-level code after it
error CS8803: Top-level statements must precede namespace and type declarations.
```

> ⚠️ **Correction:** put the `delegate` (and any `enum` or `class`) **after** the top-level code, or in its own file, as the demo does in `Delegates/MathOperation.cs`. Local functions (`static int Add(...)`) can go anywhere in the top-level code.

### 2.3 Practice projects for this session

Ready-made code for every topic is in this `Session07` folder, next to these notes (see [README.md](README.md)). There are **two separate solutions**:

```text
Session07/
├── Demo/Session07.Demo.slnx              ← one console project per topic, with short comments
│   ├── Session07.Enums                   §3
│   ├── Session07.Generics                §4
│   ├── Session07.Collections             §5
│   ├── Session07.ExtensionMethods        §6
│   ├── Session07.DelegatesLambdas        §7
│   ├── Session07.AsyncAwait              §8
│   └── Session07.CommonMistakes          §10
└── Lab/Session07.Lab.slnx                ← starters with TODOs and hints
    ├── Session07.Lab                     §12  TaskStatus, Repository<T>, FilterByPredicate (in-session lab)
    └── Session07.Assignment              §13  in-memory task tracker (assignment)
```

| | Visual Studio 2026 | VS Code |
|---|---|---|
| Open | **File → Open → Project/Solution** → `Session07.Demo.slnx` | `code Session07` |
| Pick a demo | Right-click the project → **Set as Startup Project** | In the `Demo` folder: `dotnet run --project Session07.Generics` |
| Run | `Ctrl+F5` | the command above, or `F5` → **C#** to debug |
| Lab | Open `Session07.Lab.slnx` → pick `Session07.Lab` or `Session07.Assignment` → `Ctrl+F5` | In the `Lab` folder: `dotnet run --project Session07.Lab` |

None of this session's programs read keyboard input, so they all run with F5 in VS Code too.

---

## 3. Enums

> ▶ **Run it:** `Session07.Enums` in [`Demo`](Demo/Session07.Enums/Program.cs) — `dotnet run --project Session07.Enums`

### 3.1 Defining and using an enum

**An enum is a named set of integer constants.** Use one whenever a value can only be one of a **fixed list**: a task's status, a priority, a day of the week.

```csharp
public enum TaskStatus
{
    Pending,      // = 0
    InProgress,   // = 1
    Completed,    // = 2
    Cancelled     // = 3
}

TaskStatus status = TaskStatus.InProgress;
if (status == TaskStatus.Completed)
{
    Console.WriteLine("Done!");
}
```

**Why not a string or a number?** With a string, a typo compiles and fails silently. With an enum, the compiler catches it.

```mermaid
flowchart LR
    subgraph STR["Magic string"]
        direction TB
        S1["status = #quot;Complted#quot;"] -->|"compiles"| S2["❌ bug found later<br/>if ever"]
    end
    subgraph ENM["Enum"]
        direction TB
        E1["status = TaskStatus.Complted"] -->|"build fails"| E2["✅ CS0117 at once<br/>IntelliSense lists values"]
    end
    STR ~~~ ENM
```

- Members are numbered **from 0** automatically. You can choose the numbers: `Low = 1, Medium = 2, High = 3, Critical = 10`.
- The enum is a **type**: `status = "Done";` gives `error CS0029: Cannot implicitly convert type 'string' to 'TaskStatus'`.
- `Enum.GetValues<TaskStatus>()` lists every member: `Pending, InProgress, Completed, Cancelled`.

```mermaid
flowchart LR
    subgraph NAMES["What you write"]
        direction TB
        N0["TaskStatus.Pending"]
        N1["TaskStatus.InProgress"]
        N2["TaskStatus.Completed"]
        N3["TaskStatus.Cancelled"]
    end
    subgraph NUMS["What is stored"]
        direction TB
        V0["0"]
        V1["1"]
        V2["2"]
        V3["3"]
    end
    N0 --> V0
    N1 --> V1
    N2 --> V2
    N3 --> V3
```

> ⚠️ **Watch the name `TaskStatus`.** .NET already has `System.Threading.Tasks.TaskStatus`, and that namespace is imported automatically in every .NET 10 console and web project. Put your enum in a namespace (say `MyApp.Models`), add `using MyApp.Models;`, and the name means two things:
> ```text
> error CS0104: 'TaskStatus' is an ambiguous reference between 'MyApp.Models.TaskStatus' and 'System.Threading.Tasks.TaskStatus'
> ```
> Fix: add an **alias** in that file, `using TaskStatus = MyApp.Models.TaskStatus;` (the demo and the lab starter do this), or pick another name such as `WorkItemStatus`. Code **inside** `MyApp.Models` itself sees its own enum first and has no problem.

```mermaid
flowchart LR
    U["TaskStatus s;<br/>in Program.cs"] --> Q{"which TaskStatus?"}
    Q -->|"your using"| M["MyApp.Models.TaskStatus"]
    Q -->|"implicit using"| T["System.Threading.Tasks.TaskStatus"]
    M --> ERR["❌ CS0104"]
    T --> ERR
    ERR -->|"fix"| AL["using TaskStatus =<br/>MyApp.Models.TaskStatus;"]
```

### 3.2 `switch` expression on an enum

A `switch` expression ([Session 03 §5.4](../Session03/dotnet-backend-session-03-notes.md#54-switch-expression-c-8-returns-a-value)) maps each enum value to a result:

```csharp
string label = status switch
{
    TaskStatus.Pending => "Not started",
    TaskStatus.InProgress => "In progress",
    TaskStatus.Completed => "Done",
    TaskStatus.Cancelled => "Cancelled",
    _ => "Unknown"
};
// Pending    → Not started
// InProgress → In progress
// Completed  → Done
// Cancelled  → Cancelled
```

> ⚠️ **Correction:** the deck says *"the compiler warns if you miss a case"*. That's only true **without** the `_` arm. With `_ => "Unknown"`, a missing member silently goes to `"Unknown"`. What the compiler really says:
>
> | Your arms | Compiler says |
> |---|---|
> | A named member is missing, no `_` | `warning CS8509: The switch expression does not handle all possible values of its input type (it is not exhaustive). For example, the pattern 'TaskStatus.Cancelled' is not covered.` |
> | Every named member, no `_` | `warning CS8524: ... involving an unnamed enum value. For example, the pattern '(TaskStatus)4' is not covered.` |
> | Anything + `_` | No warning |
>
> CS8524 appears because an enum variable can hold **any** int ([§3.3](#33-conversions-int-and-string)). So: list every member **and** keep `_` for bad values, and when you add a new member, search for the switches yourself.

```mermaid
flowchart TD
    Q1{"Has a _ arm?"} -->|"Yes"| OK["no warning<br/>missing cases go to _"]
    Q1 -->|"No"| Q2{"Every named<br/>member listed?"}
    Q2 -->|"No"| W1["warning CS8509"]
    Q2 -->|"Yes"| W2["warning CS8524<br/>(e.g. (TaskStatus)4)"]
```

### 3.3 Conversions: int and string

```csharp
int value = (int)TaskStatus.InProgress;          // 1
TaskStatus s = (TaskStatus)2;                    // Completed

TaskStatus parsed = Enum.Parse<TaskStatus>("Completed");                 // Completed
bool ok = Enum.TryParse<TaskStatus>("Invalid", out TaskStatus result);   // ok = false, no exception
```

```mermaid
flowchart LR
    I["int<br/>2"] -->|"(TaskStatus)2"| E["enum<br/>TaskStatus.Completed"]
    E -->|"(int)status"| I
    E -->|"ToString()"| S["string<br/>#quot;Completed#quot;"]
    S -->|"Parse / TryParse"| E
```

- `Enum.Parse` **throws** if the text doesn't match: `ArgumentException: Requested value 'Done' was not found.` **Prefer `TryParse`** for anything that comes from users or other systems.
- Parsing is **case-sensitive** by default: `TryParse("completed")` → `false`. Pass `ignoreCase: true` to accept any case.

**The surprises** (all from the demo's output):

```text
(TaskStatus)99         = 99   IsDefined: False ⚠️
TryParse("1")          = True  → InProgress defined: True
TryParse("99")         = True  → 99         defined: False
```

- A cast accepts **any** int, even one with no name. No error, no exception.
- `TryParse` accepts **numbers as text** too, including numbers with no member.
- So after a cast or `TryParse` from outside input, check **`Enum.IsDefined(value)`**.

```mermaid
flowchart LR
    IN["user text"] --> TP{"Enum.TryParse?"}
    TP -->|"false"| BAD["reject:<br/>not a name"]
    TP -->|"true"| DEF{"Enum.IsDefined?"}
    DEF -->|"false"| BAD2["reject:<br/>e.g. #quot;99#quot;"]
    DEF -->|"true"| USE["✅ use it"]
```

### 3.4 `[Flags]` enums

A normal enum holds **one** value. A **`[Flags]`** enum can hold **several at once**, like a set of checkboxes. Each member must be a different **power of 2** (1, 2, 4, 8…), so each one owns its own **bit**.

```csharp
[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,     // 0001
    Write = 2,    // 0010
    Delete = 4,   // 0100
    Admin = Read | Write | Delete   // 0111 = 7
}

Permissions userPerms = Permissions.Read | Permissions.Write;
bool canWrite = userPerms.HasFlag(Permissions.Write);   // true
Console.WriteLine(userPerms);                            // Read, Write
```

```mermaid
flowchart LR
    R["Read<br/>0001"] -->|"OR"| RW["Read | Write<br/>0011 = 3<br/>prints #quot;Read, Write#quot;"]
    W["Write<br/>0010"] -->|"OR"| RW
    RW -->|"HasFlag(Write)"| T["bit 0010 is on<br/>true"]
    RW -->|"HasFlag(Delete)"| F["bit 0100 is off<br/>false"]
```

| Operation | Code | Result in the demo |
|---|---|---|
| Combine | `Read \| Write` | `Read, Write (3)` |
| Check | `perms.HasFlag(Write)` or `(perms & Write) != 0` | `True` |
| Add | `perms \|= Delete` | `Admin (7)` |
| Remove | `perms &= ~Write` | `Read, Delete (5)` |

- `|` is **bitwise OR** (turn bits on), `&` is **bitwise AND** (keep only shared bits), `~` **flips** every bit.
- ⚠️ `HasFlag(Permissions.None)` is **always `true`** (every value "contains" zero bits). Test for "nothing" with `perms == Permissions.None`.
- If two members share a bit (`Delete = 3` instead of `4`), `Delete.HasFlag(Read)` becomes `true`. The demo's Common Mistakes shows it.

---

## 4. Generics

> ▶ **Run it:** `Session07.Generics` in [`Demo`](Demo/Session07.Generics/Program.cs) — `dotnet run --project Session07.Generics`

**Generics let you write code once, with a placeholder type `T`, and the compiler fills in the real type** each time you use it. You've already used them: `List<string>`, `IComparable<Student>`, `IEnumerable<int>`.

### 4.1 The problem generics solve

Without generics you'd either write one method **per type**, or use `object` for everything:

| Without generics | Problem |
|---|---|
| `DoubleInts(int[])`, `DoubleStrings(string[])`… | **Duplicated code**: one copy per type |
| Store everything as `object` | **No type safety**: wrong casts only fail at runtime |
| Put an `int` into an `object` | **Boxing**: the int is copied into a new heap object, which costs time and memory |

```csharp
var objBox = new ObjectBox(42);          // 42 is boxed into an object
int back = (int)objBox.Value;            // must cast back
string wrong = (string)objBox.Value;     // compiles... ❌ InvalidCastException at runtime

var box = new Box<int>(42);
int value = box.Value;                   // ✅ no cast
// string s = box.Value;  → error CS0029: Cannot implicitly convert type 'int' to 'string'
```

```mermaid
flowchart LR
    subgraph OBJ["object: checked late"]
        direction TB
        O1["ObjectBox(42)"] --> O2["(string)Value"]
        O2 -->|"at runtime"| O3["❌ InvalidCastException"]
    end
    subgraph GEN["Box#lt;int#gt;: checked early"]
        direction TB
        G1["Box#lt;int#gt;(42)"] --> G2["string s = Value"]
        G2 -->|"at build"| G3["❌ CS0029<br/>fix before running"]
    end
    OBJ ~~~ GEN
```

**A bug the compiler catches is a bug your users never see.**

### 4.2 Generic methods

```csharp
static T[] Duplicate<T>(T[] items)
{
    T[] result = new T[items.Length * 2];
    items.CopyTo(result, 0);
    items.CopyTo(result, items.Length);
    return result;
}

int[] doubled = Duplicate(new[] { 1, 2, 3 });          // 1, 2, 3, 1, 2, 3
string[] names = Duplicate(new[] { "Alice", "Bob" });  // Alice, Bob, Alice, Bob
double[] halves = Duplicate<double>(new[] { 0.5 });    // 0.5, 0.5   (T written explicitly)
```

| Term | Meaning | In the example |
|---|---|---|
| **Type parameter** | The placeholder, in `< >` after the name | `T` in `Duplicate<T>` |
| **Type argument** | The real type used for `T` | `int`, `string`, `double` |
| **Type inference** | The compiler works out `T` from the arguments | `Duplicate(new[] { 1, 2, 3 })` → `T = int` |

```mermaid
flowchart LR
    CALL["Duplicate(new[] { 1, 2, 3 })"] --> INF{"compiler:<br/>argument is int[]"}
    INF -->|"T = int"| M["Duplicate#lt;int#gt;<br/>int[] in, int[] out"]
```

### 4.3 Generic classes

```csharp
public class Box<T>
{
    public T Value { get; private set; }
    public Box(T value) => Value = value;
    public override string ToString() => $"Box<{typeof(T).Name}>({Value})";
}

var intBox = new Box<int>(42);         // Box<Int32>(42)
var strBox = new Box<string>("hello"); // Box<String>(hello)
```

- `typeof(T).Name` prints the .NET name of the type: `int` is `Int32`, `string` is `String`.
- **`Box<int>` and `Box<string>` are different types** (`intBox.GetType() == strBox.GetType()` → `False`).
- A class can have several type parameters, like `Dictionary<TKey, TValue>`. The demo's `Pair<string, int>("Alice", 95)` prints `(Alice, 95)`.

```mermaid
flowchart TD
    T["class Box#lt;T#gt;<br/>one template"] -->|"T = int"| B1["Box#lt;int#gt;<br/>Value is an int"]
    T -->|"T = string"| B2["Box#lt;string#gt;<br/>Value is a string"]
    T -->|"T = User"| B3["Box#lt;User#gt;<br/>Value is a User"]
```

### 4.4 Type constraints

Inside a generic method, the compiler only knows that `T` is *some* type, so you can't do much with it. A **constraint** (`where T : ...`) promises what `T` can do, which unlocks those members.

```csharp
// T must implement IComparable<T>, so CompareTo is allowed
static T Max<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) > 0 ? a : b;
}
Max(3, 7);                 // 7
Max("apple", "banana");    // banana

// T must be a class with a public parameterless constructor, so new T() is allowed
static T CreateInstance<T>() where T : class, new()
{
    return new T();
}
```

| Constraint | Meaning | Lets you |
|---|---|---|
| `where T : class` | `T` must be a reference type | use `null` for `T` |
| `where T : struct` | `T` must be a value type | rely on it never being `null` |
| `where T : new()` | `T` must have a public parameterless constructor | write `new T()` |
| `where T : ISomeInterface` | `T` must implement that interface | call the interface's members |
| `where T : SomeBaseClass` | `T` must be that class or derive from it | call the base class's members |
| `where T : notnull` | `T` must be a non-nullable type | (used by `Dictionary<TKey, …>` keys) |

Combine them with commas: `where T : class, IHasId, new()`. `new()` must come last.

The demo's `FindById` shows why constraints matter for repositories: it works for **any** type that has an `Id`:

```csharp
public interface IHasId { int Id { get; } }

static T? FindById<T>(IEnumerable<T> items, int id) where T : class, IHasId
{
    foreach (T item in items)
    {
        if (item.Id == id)   // allowed: the constraint guarantees Id
        {
            return item;
        }
    }
    return null;
}
// FindById(users, 2)     = User #2 Bob
// FindById(products, 7)  = Product #7 Laptop
// FindById(users, 99)    = null (not found)
```

```mermaid
flowchart TD
    Q{"What must your code<br/>do with T?"} -->|"only store it"| N["no constraint"]
    Q -->|"compare values"| C["where T : IComparable#lt;T#gt;"]
    Q -->|"create one"| NW["where T : new()"]
    Q -->|"read .Id"| I["where T : IHasId"]
    Q -->|"return null"| CL["where T : class"]
```

**What breaks without the right constraint:**

| Code | Error |
|---|---|
| `new T()` without `new()` | `CS0304: Cannot create an instance of the variable type 'T' because it does not have the new() constraint` |
| `a > b` on two `T` values | `CS0019: Operator '>' cannot be applied to operands of type 'T' and 'T'` |
| `Max(new object(), new object())` | `CS0311: The type 'object' cannot be used as type parameter 'T' ... There is no implicit reference conversion from 'object' to 'System.IComparable<object>'.` |
| `CreateInstance<int>()` | `CS0452: The type 'int' must be a reference type in order to use it as parameter 'T' ...` |
| `CreateInstance<NoCtor>()` (only has `NoCtor(int x)`) | `CS0310: 'NoCtor' must be a non-abstract type with a public parameterless constructor ...` |

### 4.5 `default(T)`

When you need "no value" for an unknown `T`, use **`default`**. It's `0` for numbers, `false` for `bool`, and `null` for reference types:

```text
default(int)           = 0
default(bool)          = False
default(string)        = null
```

---

## 5. Collections

> ▶ **Run it:** `Session07.Collections` in [`Demo`](Demo/Session07.Collections/Program.cs) — `dotnet run --project Session07.Collections`

Arrays ([Session 03 §7](../Session03/dotnet-backend-session-03-notes.md#7-arrays)) have a **fixed size**. **Collections grow and shrink as you add and remove items**, and each one is built for a different job.

**Big-O in one line:** how the work grows as the collection grows. **O(1)** = about the same time for 10 items or 10 million. **O(n)** = time grows with the number of items.

### 5.1 `List<T>` — ordered, resizable

```csharp
var fruits = new List<string> { "apple", "banana" };
fruits.Add("cherry");
fruits.Insert(1, "avocado");
fruits.Remove("banana");
fruits.RemoveAt(0);
Console.WriteLine(fruits.Count);               // 2
Console.WriteLine(fruits.Contains("cherry"));  // True
Console.WriteLine(fruits[0]);                  // avocado
fruits.Sort();
```

The list after each step (from the demo):

```text
start                  → [apple, banana]
Add("cherry")          → [apple, banana, cherry]
Insert(1, "avocado")   → [apple, avocado, banana, cherry]
Remove("banana")       → [apple, avocado, cherry]
RemoveAt(0)            → [avocado, cherry]
```

```mermaid
flowchart LR
    subgraph BEFORE["Before Insert(1, #quot;avocado#quot;)"]
        direction TB
        A0["[0] apple"] ~~~ A1["[1] banana"] ~~~ A2["[2] cherry"]
    end
    subgraph AFTER["After: items shift right"]
        direction TB
        B0["[0] apple"] ~~~ B1["[1] avocado ✨"] ~~~ B2["[2] banana"] ~~~ B3["[3] cherry"]
    end
    BEFORE -->|"Insert(1, …)"| AFTER
```

| Operation | Cost | Why |
|---|---|---|
| `list[i]` | **O(1)** | jumps straight to position `i` |
| `Add` at the end | **O(1)** on average ("amortized") | usually free space at the end; sometimes the list copies itself into a bigger array |
| `Insert` / `Remove` in the middle | **O(n)** | every item after it shifts |
| `Contains` / `IndexOf` | **O(n)** | checks items one by one |

- `fruits[10]` on a 2-item list → `ArgumentOutOfRangeException`.
- 🆕 **Collection expressions** (C# 12): `List<string> more = ["kiwi", .. fruits];` → `[kiwi, avocado, blueberry, cherry]`.

### 5.2 `Dictionary<TKey, TValue>` — key-value lookup

```csharp
var scores = new Dictionary<string, int>
{
    { "Alice", 95 },
    { "Bob", 82 }
};
scores["Carol"] = 91;                           // adds a new key
scores.TryGetValue("Bob", out int bobScore);    // 82

foreach (var (name, score) in scores)
{
    Console.WriteLine($"{name}: {score}");
}
```

**A dictionary is like a phone book: you look up by the key (the name), not by position.** Lookup by key is **O(1)** on average, however big it gets.

```mermaid
flowchart LR
    K["key #quot;Bob#quot;"] -->|"hash code"| H["bucket number"]
    H -->|"jump straight there"| V["value 82"]
    K2["key #quot;Zed#quot;"] -->|"hash code"| H2["empty bucket"]
    H2 --> M["TryGetValue → false<br/>dict[key] → exception"]
```

| Call | Missing key | Existing key |
|---|---|---|
| `scores["Zed"]` (read) | ❌ `KeyNotFoundException: The given key 'Zed' was not present in the dictionary.` | the value |
| `scores["Bob"] = 85` (write) | adds it | **overwrites** it |
| `scores.Add("Alice", 100)` | adds it | ❌ `ArgumentException: An item with the same key has already been added. Key: Alice` |
| `scores.TryGetValue("Zed", out int v)` | `false`, `v = 0` | `true`, `v` = the value |
| `scores.GetValueOrDefault("Zed", -1)` | `-1` (your fallback) | the value |
| `scores.ContainsKey("Alice")` | `false` | `true` |

- **Keys must be unique**; values can repeat.
- `foreach (var (name, score) in scores)` **deconstructs** each `KeyValuePair` into two variables.
- Don't rely on the **order** of a `Dictionary`: it isn't guaranteed. Sort the keys if order matters.

### 5.3 `HashSet<T>` — unique membership

```csharp
var tags = new HashSet<string> { "csharp", "dotnet" };
tags.Add("csharp");                    // no duplicate added (returns false)
bool has = tags.Contains("dotnet");    // true
```

- **No duplicates**: `Add` returns `false` if the item is already there.
- `Contains` is **O(1)**, compared with O(n) for a `List<T>`. Use a set when you only ask "is it in there?".
- Quick de-duplication: `new HashSet<string>(visitors)` turned 5 visits into **3** unique visitors in the demo.

```mermaid
flowchart LR
    IN["ali, sara, ali,<br/>omar, sara"] -->|"new HashSet(…)"| SET["ali, sara, omar<br/>3 unique"]
    SET -->|"Contains(#quot;sara#quot;)"| Y["true, O(1)"]
```

### 5.4 `Queue<T>` and `Stack<T>`

> ℹ️ Session 06's "Next session" list included `Queue<T>` and `Stack<T>`, but the Session 07 deck doesn't cover them. They're short, so here they are; check with the instructor whether they're part of this session.

| | `Queue<T>` | `Stack<T>` |
|---|---|---|
| Order | **FIFO**: first in, first out | **LIFO**: last in, first out |
| Add | `Enqueue(x)` | `Push(x)` |
| Take | `Dequeue()` | `Pop()` |
| Look without taking | `Peek()` | `Peek()` |
| Real-world | a line at a counter, a job queue | browser "Back", undo |

```mermaid
flowchart LR
    subgraph Q["Queue: FIFO"]
        direction TB
        QIN["Enqueue<br/>adds at the back"] --> Q3["order 3"] --> Q2["order 2"] --> Q1["order 1"] --> QOUT["Dequeue<br/>→ order 1"]
    end
    subgraph S["Stack: LIFO"]
        direction TB
        SIN["Push / Pop<br/>at the top → page C"] --> S3["page C (top)"] --> S2["page B"] --> S1["page A"]
    end
    Q ~~~ S
```

### 5.5 `IEnumerable<T>` and choosing a collection

**Accept `IEnumerable<T>` as a parameter** when the method only loops over the items ([Session 06 §7.3](../Session06/dotnet-backend-session-06-notes.md#73-ienumerablet--iteration-support)). Callers can then pass any collection:

```csharp
static void PrintAll(IEnumerable<string> items)
{
    foreach (var item in items)
        Console.WriteLine(item);
}

PrintAll(new List<string> { "a", "b" });
PrintAll(new string[] { "x", "y" });
PrintAll(tags);    // a HashSet works too
```

| Type | Use when |
|---|---|
| `List<T>` | Ordered list; need index access or frequent add/remove at the end |
| `Dictionary<K,V>` | Fast lookup by a unique key |
| `HashSet<T>` | Only care about membership; no duplicates allowed |
| `Queue<T>` / `Stack<T>` | Process in arrival order / most recent first |
| `IEnumerable<T>` | **Parameter type** when you only need to iterate |

```mermaid
flowchart TD
    Q1{"Look things up<br/>by a key?"} -->|"Yes"| D["Dictionary#lt;K,V#gt;"]
    Q1 -->|"No"| Q2{"Only need<br/>#quot;is it there?#quot;"}
    Q2 -->|"Yes"| H["HashSet#lt;T#gt;"]
    Q2 -->|"No"| Q3{"Take items in a<br/>fixed order?"}
    Q3 -->|"oldest first"| QU["Queue#lt;T#gt;"]
    Q3 -->|"newest first"| ST["Stack#lt;T#gt;"]
    Q3 -->|"No"| L["List#lt;T#gt;"]
```

---

## 6. Extension Methods

> ▶ **Run it:** `Session07.ExtensionMethods` in [`Demo`](Demo/Session07.ExtensionMethods/Program.cs) — `dotnet run --project Session07.ExtensionMethods`

### 6.1 Adding methods to existing types

**An extension method adds a method to a type you can't change** (like `string`, or a class from a library) without inheriting from it. You call it as if it were part of the type.

Three rules:

1. It lives in a **`static` class**.
2. It's a **`static` method**.
3. Its first parameter starts with **`this`**: `this string value` means "this method extends `string`".

```csharp
public static class StringExtensions
{
    public static bool IsNullOrEmpty(this string? value) => string.IsNullOrEmpty(value);

    public static string Truncate(this string value, int maxLength)
    {
        if (value.Length <= maxLength)
            return value;
        return value[..maxLength].TrimEnd() + "...";
    }
}

string title = "This is a very long title";
Console.WriteLine(title.Truncate(20));   // This is a very long...
```

```mermaid
flowchart LR
    W["title.Truncate(20)<br/>what you write"] -->|"compiler rewrites"| R["StringExtensions<br/>.Truncate(title, 20)<br/>what really runs"]
    R --> O["#quot;This is a very long...#quot;"]
```

> ⚠️ **Correction:** two small bugs in the deck's `StringExtensions`:
> - **`Truncate`**: `value[..20]` of `"This is a very long title"` is `"This is a very long "`, ending in a **space**. The real output is `"This is a very long ..."`, not the `"This is a very long..."` the slide shows. Add `.TrimEnd()` before `"..."`, as above.
> - **`IsNullOrEmpty(this string value)`**: the method exists to handle `null`, but the parameter says it can't be null. Calling it on a `string?` gives `warning CS8604: Possible null reference argument for parameter 'value'`. Declare it `this string? value`.

- You need a `using` for the extension class's **namespace**; without it, `title.Truncate(20)` gives `error CS1061: 'string' does not contain a definition for 'Truncate' ...`.
- An extension method can't see `private` members of the type: it's still an outside method.
- **Did you know?** Every LINQ method (`Where`, `Select`, `FirstOrDefault`…) is an extension method on `IEnumerable<T>`. `numbers.Where(n => n > 1)` and `Enumerable.Where(numbers, n => n > 1)` are the same call.

### 6.2 Generic extension methods

Combine generics and `this IEnumerable<T>` and one method works on **every** collection:

```csharp
public static class EnumerableExtensions
{
    public static string ToCommaList<T>(this IEnumerable<T> items) => string.Join(", ", items);
    public static bool IsEmpty<T>(this IEnumerable<T> items) => !items.Any();
}

new[] { 3, 1, 2 }.ToCommaList();                    // 3, 1, 2
new List<string> { "Alice", "Bob" }.ToCommaList();  // Alice, Bob
new HashSet<int>().IsEmpty();                       // True
```

This is exactly what the lab's `FilterByPredicate<T>` is ([§12](#12-lab-task-repository)).

### 6.3 🆕 C# 14 extension members

C# 14 adds **extension blocks**: one `extension(...)` block can add **properties** and **static members**, not just methods:

```csharp
public static class StringExtensionMembers
{
    extension(string value)                 // members for a string instance
    {
        public int WordCount => value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    extension(string)                       // static members on the type itself
    {
        public static bool IsBlank(string? text) => string.IsNullOrWhiteSpace(text);
    }
}

"This is a very long title".WordCount;   // 6   ← an extension property
string.IsBlank("   ");                   // True ← an extension static method
```

The classic `this` syntax still works and is what you'll see in most code. Extension blocks are new in .NET 10.

---

## 7. Delegates & Lambdas

> ▶ **Run it:** `Session07.DelegatesLambdas` in [`Demo`](Demo/Session07.DelegatesLambdas/Program.cs) — `dotnet run --project Session07.DelegatesLambdas`

**Delegates let you pass behaviour as data:** store a method in a variable, pass it to another method, and call it later. This is the foundation of LINQ and of how ASP.NET Core configures your app.

### 7.1 Delegates

A **delegate** is a type that describes a **method shape** (its parameters and return type). A variable of that type can hold **any** method with that shape.

```csharp
delegate int MathOperation(int a, int b);   // "a method: (int, int) → int"

static int Add(int a, int b) => a + b;
static int Multiply(int a, int b) => a * b;

MathOperation op = Add;            // store the method (no parentheses!)
Console.WriteLine(op(3, 4));       // 7
op = Multiply;
Console.WriteLine(op(3, 4));       // 12
```

```mermaid
flowchart LR
    OP["MathOperation op"] -->|"op = Add"| A["Add(a, b)<br/>a + b"]
    OP -.->|"op = Multiply"| M["Multiply(a, b)<br/>a * b"]
    CALL["op(3, 4)"] --> OP
```

**Passing behaviour as a parameter** is the real power:

```csharp
static int Calculate(int a, int b, MathOperation operation) => operation(a, b);

Calculate(10, 5, Add);        // 15
Calculate(10, 5, Multiply);   // 50
```

- `op = Add` stores the method; `op(3, 4)` calls it. `op = Add()` would try to call `Add` with no arguments.
- A method with the wrong shape doesn't fit: `op = Console.WriteLine;` → `error CS0123: No overload for 'WriteLine' matches delegate 'MathOperation'`.
- Remember [§2.2](#22-top-level-code-comes-first): in `Program.cs` the `delegate` declaration goes **after** the top-level code.

### 7.2 Built-in delegate types

You rarely declare your own delegate types. .NET has ready-made ones for almost every shape:

| Type | Signature | Use |
|---|---|---|
| `Action` | `void ()` | No return value, no parameters |
| `Action<T>` | `void (T)` | No return value, one parameter |
| `Func<TResult>` | `TResult ()` | Returns a value, no parameters |
| `Func<T, TResult>` | `TResult (T)` | Returns a value, one parameter |
| `Predicate<T>` | `bool (T)` | Condition check on a value |

- `Func` and `Action` go up to **16** parameters: `Func<int, int, int>` takes two ints and returns an int. **In `Func`, the last type is always the return type.**
- `MathOperation` above is the same shape as `Func<int, int, int>`.

```mermaid
flowchart TD
    Q1{"Does it return<br/>a value?"} -->|"No"| AC["Action / Action#lt;T#gt;"]
    Q1 -->|"Yes"| Q2{"Returns bool, to<br/>test one item?"}
    Q2 -->|"Yes"| PR["Predicate#lt;T#gt;<br/>or Func#lt;T, bool#gt;"]
    Q2 -->|"No"| FU["Func#lt;…, TResult#gt;"]
```

### 7.3 Lambda expressions

A **lambda** is a small **method without a name**, written right where you need it. It's the usual way to create a delegate.

```csharp
Func<int, int> square = x => x * x;
Action<string> print = msg => Console.WriteLine(msg);
Predicate<int> isEven = n => n % 2 == 0;

Console.WriteLine(square(5));   // 25
print("Hello");                 // Hello
Console.WriteLine(isEven(4));   // True
```

```mermaid
flowchart LR
    P["x<br/>parameters"] --> AR["=#gt;"]
    AR --> B["x * x<br/>body: the result"]
    B -.->|"same as"| M["static int Square(int x)<br/>{ return x * x; }"]
```

| Form | Example |
|---|---|
| One parameter | `x => x * 2` |
| No parameters | `() => 4` |
| Several parameters | `(a, b) => a + b` |
| Statement body (several lines) | `x => { string size = x > 10 ? "big" : "small"; return $"{x} is {size}"; }` |

- Read `=>` as **"goes to"**: `x => x * x` is "x goes to x times x".
- The parameter **types come from the delegate type**: in `Func<int, int> square = x => x * x;`, `x` is an `int`.
- A lambda can use variables from **outside** it (a **closure**). In the demo, `Action increment = () => counter++;` called twice leaves `counter` at `2`.

### 7.4 Lambdas with collections (LINQ preview)

```csharp
var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
var evens = numbers.Where(n => n % 2 == 0);       // 2, 4, 6, 8, 10
var squares = numbers.Select(n => n * n);          // 1, 4, 9, … 100
int first = numbers.FirstOrDefault(n => n > 5);   // 6

var words = new List<string> { "banana", "apple", "kiwi" };
words.Sort((a, b) => a.Length.CompareTo(b.Length));   // kiwi, apple, banana
```

```mermaid
flowchart LR
    N["numbers<br/>1 … 10"] --> W["Where(n =#gt; n % 2 == 0)<br/>2, 4, 6, 8, 10"]
    W --> S["Select(n =#gt; n * n)<br/>4, 16, 36, 64, 100"]
```

| Method | Delegate it takes | Returns |
|---|---|---|
| `Where(n => …)` | `Func<T, bool>` | the items that pass |
| `Select(n => …)` | `Func<T, TResult>` | each item transformed |
| `FirstOrDefault(n => …)` | `Func<T, bool>` | the first match, or `default` |
| `Any(n => …)` / `Count(n => …)` | `Func<T, bool>` | `bool` / `int` |
| `OrderBy(n => …)` | `Func<T, TKey>` | sorted by that key |
| `List.Sort((a, b) => …)` | `Comparison<T>` | sorts the list in place ([Session 06 §7.1](../Session06/dotnet-backend-session-06-notes.md#71-icomparablet--natural-sort-order) without changing the class) |
| `List.FindAll(n => …)` | `Predicate<T>` | a new `List<T>` |

- A **method group** works anywhere a lambda does: `numbers.Where(IsOdd)` passes the method `IsOdd`.

> ⚠️ **Correction:** the deck writes `int? first = numbers.FirstOrDefault(n => n > 5);`. The `int?` suggests "null when not found", but **`FirstOrDefault` returns `default(int)`, which is `0`**:
> ```text
> FirstOrDefault(n > 5)    = 6
> FirstOrDefault(n > 50)   = 0   ← not found gives 0, not null ⚠️
> ```
> A real `0` and "not found" look the same. Use `Any(...)` first, or pass your own fallback: `FirstOrDefault(n => n > 50, -1)` → `-1`.

**Deferred execution:** `Where` and `Select` don't run when you write them; they run **each time you loop** over the result.

```text
before Add(11)           = 9, 10
after  Add(11)           = 9, 10, 11   ← same query, new result
ToList() snapshot        = 9, 10, 11   ← 12 not included
```

```mermaid
flowchart LR
    Q["var big = numbers<br/>.Where(n =#gt; n #gt; 8)"] -->|"nothing runs yet"| L1["loop 1<br/>9, 10"]
    L1 --> ADD["numbers.Add(11)"]
    ADD --> L2["loop 2: runs again<br/>9, 10, 11"]
    Q -->|".ToList()"| SNAP["runs now<br/>fixed copy"]
```

**Need a fixed result? Call `.ToList()`.** LINQ gets a full session later in the course.

---

## 8. async / await

> ▶ **Run it:** `Session07.AsyncAwait` in [`Demo`](Demo/Session07.AsyncAwait/Program.cs) — `dotnet run --project Session07.AsyncAwait`

### 8.1 Why async matters in Web APIs

Almost every Web API request **waits** for something: a database, another service, a file. That waiting is **I/O** (input/output), and the CPU does nothing during it.

- **Synchronous** code: the thread **blocks** and sits idle until the I/O finishes.
- **Asynchronous** code: the thread is **released back to the thread pool** during the wait, and serves other requests meanwhile.
- **Result:** the same server handles **more requests with fewer threads**.

Real-world idea: a waiter takes your order to the kitchen. A **blocking** waiter stands at the kitchen door until your food is ready. An **async** waiter serves other tables and comes back when the kitchen calls.

```mermaid
flowchart LR
    subgraph SYNC["Synchronous"]
        direction TB
        A1["request 1 arrives"] --> A2["thread waits<br/>for the database 💤"]
        A2 --> A3["thread busy the whole time<br/>request 2 must wait"]
    end
    subgraph ASYNC["Asynchronous"]
        direction TB
        B1["request 1 arrives"] --> B2["await database<br/>thread released"]
        B2 --> B3["same thread serves<br/>request 2 ✅"]
        B3 --> B4["database done:<br/>request 1 resumes"]
    end
    SYNC ~~~ ASYNC
```

> **Key idea:** every controller action and service method in the course will be `async`. This isn't optional in ASP.NET Core; it's the expected pattern.

### 8.2 `Task<T>` and `await`

- **`Task<T>`** represents an operation that **will finish in the future** and give a value of type `T`. **`Task`** is the same with no value.
- **`await`** waits for a task **without blocking the thread**, then gives you its result.
- A method that uses `await` must be marked **`async`** and return `Task` or `Task<T>`.

```csharp
static async Task<string> FetchDataAsync()
{
    await Task.Delay(1000);   // simulates slow I/O
    return "Data loaded";
}

// Calling it — top-level code can use await directly
string result = await FetchDataAsync();
Console.WriteLine(result);   // Data loaded
```

> ⚠️ **Correction:** the deck declares `public async Task<string> FetchDataAsync()`. Inside a class that's fine, but pasted into `Program.cs` it becomes a **local function**, where access modifiers aren't allowed: `error CS0106: The modifier 'public' is not valid for this item`. Use `static async Task<string> FetchDataAsync()` there, as above.

**What `await` really does:** the method **pauses** at the `await` and hands an unfinished `Task` back to its caller. When the I/O finishes, the method **resumes** where it stopped.

```mermaid
flowchart TD
    C["caller: await FetchDataAsync()"] --> M1["FetchDataAsync runs<br/>until await"]
    M1 --> AW["await Task.Delay(1000)<br/>⏸ method pauses"]
    AW -->|"thread released"| FREE["thread does other work"]
    AW -->|"1 s later"| RES["method resumes<br/>return #quot;Data loaded#quot;"]
    RES --> C2["caller gets<br/>#quot;Data loaded#quot;"]
```

You can **start** a task and **await it later**. The demo shows the task isn't finished yet when the next line runs:

```text
1. FetchDataAsync started, not finished yet
2. pending.IsCompleted  = False
3. awaited              = Data loaded
```

| Return type | Use for | Caller writes |
|---|---|---|
| `Task<T>` | async work that produces a `T` | `T x = await MethodAsync();` |
| `Task` | async work with no result | `await MethodAsync();` |
| `void` | ❌ only for event handlers | can't be awaited |

### 8.3 One after another, or at the same time

`await` one by one runs tasks **in sequence**. `Task.WhenAll` starts them **together** and waits for all of them:

```csharp
await WaitAsync(300); await WaitAsync(300); await WaitAsync(300);            // ≈ 900 ms
await Task.WhenAll(WaitAsync(300), WaitAsync(300), WaitAsync(300));          // ≈ 300 ms
```

```mermaid
flowchart LR
    subgraph SEQ["One by one: ≈ 900 ms"]
        direction LR
        S1["wait 300"] --> S2["wait 300"] --> S3["wait 300"]
    end
    subgraph PAR["Task.WhenAll: ≈ 300 ms"]
        direction TB
        P1["wait 300"]
        P2["wait 300"]
        P3["wait 300"]
    end
    SEQ ~~~ PAR
```

Use `WhenAll` only when the tasks **don't depend on each other** (for example, loading a user and their settings).

### 8.4 Rules and pitfalls

| Rule | Why |
|---|---|
| Mark a method `async` if it uses `await` | Compiler requirement: `error CS4032: The 'await' operator can only be used within an async method.` |
| Return `Task` or `Task<T>`, **not `void`** | `async void` exceptions can't be caught by callers |
| Never call `.Result` or `.Wait()` | Blocks the thread while waiting (see the correction below) |
| Name async methods with an `Async` suffix | Convention: tells callers to `await` |
| Always `await` the task | Without it you get `warning CS4014` and the exception is lost |

**`async void` vs `async Task` — what happens to an exception:**

```mermaid
flowchart LR
    subgraph AT["async Task"]
        direction TB
        T1["await FailAsync()"] --> T2["exception stored<br/>in the Task"] --> T3["✅ re-thrown at await<br/>catch works"]
    end
    subgraph AV["async void"]
        direction TB
        V1["FailVoid()"] --> V2["no Task to hold<br/>the exception"] --> V3["❌ app crashes<br/>catch never runs"]
    end
    AT ~~~ AV
```

Both were tested: `try { await FailAsync(); } catch` prints `caught: ...`, while the same `try`/`catch` around an `async void` method **didn't catch anything**, and the program stopped with `Unhandled exception. System.InvalidOperationException`.

> ⚠️ **Correction:** the deck says `.Result` / `.Wait()` *"causes deadlocks in ASP.NET Core"*. The classic deadlock happens in **old ASP.NET and desktop apps**, which have a *synchronization context*. **ASP.NET Core doesn't have one**, so it usually doesn't deadlock there. The real damage is **thread-pool starvation**: every blocked request holds a thread doing nothing, and under load the server runs out of threads and slows to a crawl. The rule is the same: **never block on async code; `await` it all the way up.** (See *ASP.NET Core best practices* in Links.)

### 8.5 Preview: an async controller action

This is the pattern every controller in the course follows from Session 08:

```csharp
// Controllers/TasksController.cs
[HttpGet("{id}")]
public async Task<IActionResult> GetTask(int id)
{
    var task = await _taskService.GetByIdAsync(id);
    if (task == null) return NotFound();
    return Ok(task);
}
```

```mermaid
flowchart LR
    REQ["GET /tasks/1"] --> ACT["GetTask(1)<br/>async action"]
    ACT -->|"await"| SVC["_taskService<br/>.GetByIdAsync(1)"]
    SVC -->|"await"| DB[("database")]
    DB --> SVC
    SVC --> Q{"task == null?"}
    Q -->|"Yes"| NF["404 NotFound"]
    Q -->|"No"| OK["200 Ok + task"]
```

The demo simulates it with a `TaskService` whose `GetByIdAsync` waits 200 ms:

```text
GET /tasks/1            = 200 Ok → Write notes
GET /tasks/99           = 404 NotFound
```

`async Task<IActionResult>` is the standard return type for controller actions that do I/O.

---

## 9. Debugging Lambdas & Async Code

| Action | Visual Studio 2026 | VS Code |
|---|---|---|
| Break **inside** a lambda | Put the cursor in the lambda body (e.g. on `n % 2 == 0`) → **F9** sets an *inline* breakpoint on just the lambda | Same: **F9** inside the lambda, or right-click → **Add Inline Breakpoint** (`Shift+F9`) |
| See LINQ results before looping | Hover the query → expand **Results View** (runs the query) | Expand **Results View** in the Variables panel |
| Check a flags value | Hover: shows `Read \| Write`; **Watch** `(int)userPerms` to see `3` | Same in Watch |
| Inspect a dictionary | Hover → expand: each entry shows `[key] = value` | Variables panel → expand |
| See all running async work | **Debug → Windows → Tasks** (`Ctrl+Shift+D, K`): each task and its status | **Call Stack** panel shows async frames |
| Step over an `await` | **F10** on the `await` line: execution continues on the next line after the task finishes | **F10**, same |

> **Try it:** in `Session07.DelegatesLambdas`, put the cursor inside `n => n % 2 == 0` and press **F9**. Run with **F5**: the program stops **once per number**, because `Where` calls your lambda for each item, and only when the results are printed (deferred execution, [§7.4](#74-lambdas-with-collections-linq-preview)).

Docs: [Debug async code (VS)](https://learn.microsoft.com/visualstudio/debugger/walkthrough-using-the-tasks-window) · [Debugging C# in VS Code](https://code.visualstudio.com/docs/csharp/debugging)

---

## 10. Common Mistakes

> ▶ **Run it:** `Session07.CommonMistakes` in [`Demo`](Demo/Session07.CommonMistakes/Program.cs) — `dotnet run --project Session07.CommonMistakes`

| Mistake | What goes wrong | Do this instead |
|---|---|---|
| `enum TaskStatus` in a namespace, used with `using` | CS0104: clashes with `System.Threading.Tasks.TaskStatus` | `using TaskStatus = MyApp.Models.TaskStatus;` or another name |
| Trusting a cast or `TryParse` result | `(Level)42` and `TryParse("7")` give values with no name | Check `Enum.IsDefined(value)` |
| `Enum.Parse` on user input | `ArgumentException` on a typo | `Enum.TryParse` |
| `[Flags]` values 1, 2, **3** | `Delete.HasFlag(Read)` is `true` | Powers of 2: 1, 2, **4**, 8 |
| `HasFlag(None)` | Always `true` | `perms == Permissions.None` |
| `dict["key"]` when the key may be missing | `KeyNotFoundException` | `TryGetValue` / `GetValueOrDefault` |
| `dict.Add(key, …)` for an existing key | `ArgumentException` | `dict[key] = value` to overwrite |
| Removing from a list inside `foreach` | `InvalidOperationException: Collection was modified; enumeration operation may not execute.` | `list.RemoveAll(predicate)` |
| `FirstOrDefault` on numbers, expecting `null` | Returns `0`, which looks like real data | `Any(...)`, or `FirstOrDefault(pred, -1)` |
| Extension method without its `using` | CS1061 | `using` the extension class's namespace |
| `a > b` on a generic `T` | CS0019 | `where T : IComparable<T>` + `CompareTo` |
| `await` in a non-`async` method | CS4032 | Mark it `async`, return `Task<T>` |
| Calling an async method without `await` | Warning CS4014; its exception is silently lost | `await` it |
| `async void`, `.Result`, `.Wait()` | Uncatchable crashes; blocked threads | `async Task` and `await` all the way up |
| A `delegate`/`enum` above the top-level code | CS8803 | Declarations after the top-level code, or in their own file |

---

## 11. Summary

- **Enums** replace magic numbers and strings with named, type-safe constants. Check outside input with `TryParse` + `IsDefined`; use **`[Flags]`** with powers of 2 for combinations.
- **Generics** let you write one implementation for any type, checked at compile time with no casts or boxing. **Constraints** (`where T : …`) say what `T` can do.
- Use **`List<T>`** for ordered data, **`Dictionary<K,V>`** for key lookup, **`HashSet<T>`** for membership, **`Queue`/`Stack`** for FIFO/LIFO, and **`IEnumerable<T>`** for method parameters.
- **Extension methods** add behaviour to existing types without changing them; they power LINQ. 🆕 C# 14 adds extension properties and static members.
- **Delegates** hold methods; **lambdas** write them inline. `Func`, `Action` and `Predicate` cover almost every shape.
- LINQ methods like `Where` and `Select` take lambdas and run **when you loop** (deferred). `FirstOrDefault` on numbers returns `0`, not `null`.
- **`async`/`await`** frees the thread while waiting for I/O. Return **`Task`/`Task<T>`**, never `async void`, and never block with `.Result` or `.Wait()`.
- Every Web API action from Session 08 is `async Task<IActionResult>`.

---

## 12. Lab: Task Repository

> ▶ **Starter code:** [`Lab/Session07.Lab`](Lab/Session07.Lab/Program.cs) — an empty `TaskStatus` enum, a given `TaskItem` class, and empty `Repository<T>` and `EnumerableExtensions` with TODOs. Run it with `dotnet run --project Session07.Lab` from the `Lab` folder.

This is the **in-session lab** (10 minutes on the agenda), using the course's Task Management domain.

**Acceptance criteria:**

- [ ] Define a `TaskStatus` enum with values: `Pending`, `InProgress`, `Completed`, `Cancelled`.
- [ ] Create a generic class `Repository<T>` with a private `List<T>`, methods `Add(T item)`, `GetAll()` returning `IEnumerable<T>`, and a `Count` property.
- [ ] Add an extension method `FilterByPredicate<T>` on `IEnumerable<T>` that returns all items matching a `Predicate<T>`.
- [ ] Write a `Func<TaskItem, string>` that formats a task as a one-line summary. Apply it with `Select` to a list and print all results.

```mermaid
flowchart LR
    TS["enum TaskStatus"] -->|"Status property"| TI["TaskItem<br/>Id, Title, Status"]
    TI -->|"stored in"| RP["Repository#lt;TaskItem#gt;<br/>Add, GetAll, Count"]
    RP -->|"GetAll()"| EX["FilterByPredicate(…)<br/>extension"]
    EX -->|"matches"| SEL["Select(format)<br/>Func#lt;TaskItem, string#gt;"]
    SEL --> OUT["print each line"]
```

### Hints

| Requirement | Hint |
|---|---|
| `TaskStatus` | Four members, numbered from 0 ([§3.1](#31-defining-and-using-an-enum)). The starter's `Program.cs` already has the `using TaskStatus = ...` alias that avoids CS0104. |
| `TaskItem.Status` | Add `public TaskStatus Status { get; set; }` to the given class; it starts as `Pending` (0). |
| `Repository<T>` | `private readonly List<T> _items = new();` — `GetAll()` returns `_items` typed as `IEnumerable<T>` ([§4.3](#43-generic-classes), [§5.5](#55-ienumerablet-and-choosing-a-collection)). |
| `Count` | `public int Count => _items.Count;` |
| `FilterByPredicate<T>` | `public static IEnumerable<T> FilterByPredicate<T>(this IEnumerable<T> items, Predicate<T> match)` in a `static` class ([§6.2](#62-generic-extension-methods)). |
| The `Func` | `Func<TaskItem, string> format = t => $"#{t.Id} {t.Title} [{t.Status}]";` then `repo.GetAll().Select(format)` ([§7.4](#74-lambdas-with-collections-linq-preview)). |

---

## 13. Assignment: In-memory Task Tracker

> ▶ **Starter code:** [`Lab/Session07.Assignment`](Lab/Session07.Assignment/Program.cs) — empty `Priority` and `Tag` enums, a given `TaskItem`, and empty `Repository<T>`, `TaskItemExtensions` and `TaskLoader` with TODOs. Run it with `dotnet run --project Session07.Assignment` from the `Lab` folder.

Build a small in-memory task tracker that applies the features from this session.

**Acceptance criteria:**

- [ ] Define a `Priority` enum: `Low`, `Medium`, `High`, `Critical`.
- [ ] Create a generic `Repository<T>` that stores items in a `List<T>` and exposes `Add`, `GetAll`, and `FindAll(Predicate<T>)`.
- [ ] Add at least two extension methods on `IEnumerable<TaskItem>` — for example, filtering by status or sorting by priority.
- [ ] Use a `Func<TaskItem, string>` with `Select` to produce a formatted summary line for each task and print the results.
- [ ] Wrap at least one operation in an async method that simulates a delay with `Task.Delay` and is called with `await`.

**Bonus:** add a `[Flags]` enum `Tag` (e.g., `Bug`, `Feature`, `Urgent`) and let each task hold combined tags. Implement a filter that returns tasks matching **any** of a given set of tags using `HasFlag`.

```mermaid
flowchart TD
    PR["enum Priority"] -->|"property of"| TI["TaskItem"]
    TG["[Flags] enum Tag<br/>bonus"] -.->|"property of"| TI
    TI -->|"created by"| LD["TaskLoader<br/>LoadTasksAsync()"]
    LD -->|"await"| RP["Repository#lt;TaskItem#gt;<br/>Add, GetAll, FindAll"]
    RP --> EXT["TaskItemExtensions<br/>.Completed() .ByPriority()"]
    EXT -->|"Select(summary)"| OUT["printed lines"]
```

```mermaid
flowchart LR
    S["await LoadTasksAsync()"] --> A["repo.Add(each)"]
    A --> F["repo.GetAll()<br/>.ByPriority()"]
    F --> SEL["Select(summary)"]
    SEL --> P["foreach line:<br/>Console.WriteLine"]
```

> ℹ️ "Filtering by status" needs a status on `TaskItem`. The starter's `TaskItem` has `IsCompleted`; you can also reuse the lab's `TaskStatus` enum. Either is fine unless the instructor says otherwise.
>
> ℹ️ For the bonus, "matching **any** of a given set of tags" with `HasFlag` needs care: `task.Tags.HasFlag(Tag.Bug | Tag.Urgent)` is true only if the task has **both**. For "any", test each flag, or use `(task.Tags & wanted) != 0`.

### Hints

| Requirement | Hint |
|---|---|
| `FindAll(Predicate<T>)` | `List<T>` already has it: `public IEnumerable<T> FindAll(Predicate<T> match) => _items.FindAll(match);` |
| Sort by priority | `tasks.OrderByDescending(t => t.Priority)` sorts by the enum's number, so `Critical` comes first. |
| Two extensions | One filter (`Where`) and one sort (`OrderBy…`), each `this IEnumerable<TaskItem> tasks` ([§6.1](#61-adding-methods-to-existing-types)). |
| The summary `Func` | `Func<TaskItem, string> summary = t => $"[{t.Priority,-8}] #{t.Id} {t.Title}";` |
| Async | `public static async Task<List<TaskItem>> LoadTasksAsync() { await Task.Delay(500); return ...; }` and `var tasks = await TaskLoader.LoadTasksAsync();` in `Program.cs` ([§8.2](#82-taskt-and-await)). |
| Bonus flags | `None = 0, Bug = 1, Feature = 2, Urgent = 4` ([§3.4](#34-flags-enums)); combine with `Tag.Bug \| Tag.Urgent`. |

### Starter skeleton

```csharp
// Repositories/Repository.cs
public class Repository<T>
{
    // TODO: private List<T>, Add, GetAll, FindAll(Predicate<T>)
}

// Extensions/TaskItemExtensions.cs
public static class TaskItemExtensions
{
    // TODO: public static IEnumerable<TaskItem> Completed(this IEnumerable<TaskItem> tasks) => ...
    // TODO: public static IEnumerable<TaskItem> ByPriority(this IEnumerable<TaskItem> tasks) => ...
}

// Program.cs
// TODO: var tasks = await TaskLoader.LoadTasksAsync();
// TODO: Func<TaskItem, string> summary = t => ...;
// TODO: foreach (var line in repo.GetAll().ByPriority().Select(summary)) Console.WriteLine(line);
```

**How to run it:**

- **Visual Studio 2026:** open `Lab\Session07.Lab.slnx`, right-click `Session07.Assignment` → **Set as Startup Project** → `Ctrl+F5`.
- **VS Code:** `dotnet run --project Session07.Assignment` from the `Lab` folder.
- **Single file:** `dotnet run tracker.cs` works too; put the enums and classes **after** the top-level code.

---

## 14. Before Next Session

**Next: [Session 08, First .NET Web API & Project Architecture](../Session08/dotnet-backend-session-08-notes.md)**

- Create a real **ASP.NET Core Web API** project from scratch.
- **Controllers**, **routing**, and the project structure you'll use for the rest of the course.
- Every action method will be `async Task<IActionResult>`, exactly what you learned today.

> ⚠️ **Correction:** the deck says *"Make sure .NET SDK 8 is installed"*. This course uses **.NET 10** (every session's code targets `net10.0`), so make sure the **.NET 10 SDK** is installed: `dotnet --version` should print `10.0.x` or newer. ℹ️ Check with the instructor if the Web API part is meant to use another version.

**To do:**

- [ ] Finish the lab ([§12](#12-lab-task-repository)) and the assignment ([§13](#13-assignment-in-memory-task-tracker)).
- [ ] Check `dotnet --version` and that VS 2026 or VS Code (with the C# Dev Kit) is ready.
- [ ] Set a breakpoint inside a lambda and watch deferred execution ([§9](#9-debugging-lambdas--async-code)).

**Think about:**

1. `Enum.TryParse<TaskStatus>("99", out var s)` returns `true`. Is `s` a valid status? How do you check?
2. Why does `Max<T>(T a, T b)` need `where T : IComparable<T>` to compile?
3. You need to check, thousands of times, whether a username is already taken. `List<string>` or `HashSet<string>`? Why?
4. What does `numbers.FirstOrDefault(n => n > 100)` return for a `List<int>` with no match?
5. What's the difference between `Func<int, bool>` and `Action<int>`?
6. Why should a method return `async Task` instead of `async void`?

<details>
<summary>Answers</summary>

1. No: `99` has no name. `TryParse` accepts any number. Check with `Enum.IsDefined(s)`, which returns `false` ([§3.3](#33-conversions-int-and-string)).
2. Without a constraint the compiler only knows `T` is *some* type, so `a.CompareTo(b)` isn't allowed. The constraint promises every `T` has `CompareTo`.
3. `HashSet<string>`: `Contains` is O(1), the same speed however many names there are. `List.Contains` checks one by one (O(n)).
4. `0`, which is `default(int)`, not `null`. Use `Any(...)` or `FirstOrDefault(n => n > 100, -1)` to tell "not found" apart.
5. `Func<int, bool>` takes an int and **returns** a bool. `Action<int>` takes an int and returns **nothing**.
6. A `Task` can be awaited, and it carries exceptions back to the caller's `try`/`catch`. With `async void` the caller can't wait for it, and an exception crashes the app.

</details>

---

## 15. Links

**Enums**

| Topic | Link |
|---|---|
| Enumeration types | <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/enum> |
| `Enum.TryParse` | <https://learn.microsoft.com/dotnet/api/system.enum.tryparse> |
| `Enum.IsDefined` | <https://learn.microsoft.com/dotnet/api/system.enum.isdefined> |
| `FlagsAttribute` | <https://learn.microsoft.com/dotnet/api/system.flagsattribute> |
| `switch` expression | <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/switch-expression> |
| Using alias directive | <https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/using-directive> |

**Generics and collections**

| Topic | Link |
|---|---|
| Generic type parameters | <https://learn.microsoft.com/dotnet/csharp/fundamentals/types/generics> |
| Constraints on type parameters | <https://learn.microsoft.com/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters> |
| `default` value expressions | <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/default> |
| Collections overview | <https://learn.microsoft.com/dotnet/standard/collections/> |
| Selecting a collection class | <https://learn.microsoft.com/dotnet/standard/collections/selecting-a-collection-class> |
| `List<T>` | <https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1> |
| `Dictionary<TKey,TValue>` | <https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2> |
| `HashSet<T>` | <https://learn.microsoft.com/dotnet/api/system.collections.generic.hashset-1> |
| `Queue<T>` / `Stack<T>` | <https://learn.microsoft.com/dotnet/api/system.collections.generic.queue-1> · <https://learn.microsoft.com/dotnet/api/system.collections.generic.stack-1> |
| Collection expressions | <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions> |

**Extension methods, delegates and lambdas**

| Topic | Link |
|---|---|
| Extension members (incl. C# 14 blocks) | <https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/extension-methods> |
| Delegates | <https://learn.microsoft.com/dotnet/csharp/programming-guide/delegates/> |
| `Func`, `Action` and other built-in delegates | <https://learn.microsoft.com/dotnet/standard/delegates-lambdas> |
| Lambda expressions | <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions> |
| LINQ overview | <https://learn.microsoft.com/dotnet/csharp/linq/> |
| Deferred execution | <https://learn.microsoft.com/dotnet/standard/linq/deferred-execution-lazy-evaluation> |

**async / await**

| Topic | Link |
|---|---|
| Asynchronous programming | <https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/> |
| Task asynchronous programming model | <https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/task-asynchronous-programming-model> |
| `Task.WhenAll` | <https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.whenall> |
| ASP.NET Core best practices (avoid blocking calls) | <https://learn.microsoft.com/aspnet/core/fundamentals/best-practices> |

**Debugging**

| Topic | Link |
|---|---|
| Tasks window (VS) | <https://learn.microsoft.com/visualstudio/debugger/walkthrough-using-the-tasks-window> |
| Debugging C# in VS Code | <https://code.visualstudio.com/docs/csharp/debugging> |
