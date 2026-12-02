# Session 07 — Practice Projects

Code for **Session 07: C# Language Features — Enums, Generics, Collections & Delegates**.
Study notes: [`dotnet-backend-session-07-notes.md`](dotnet-backend-session-07-notes.md)

Requires the **.NET 10 SDK** (`dotnet --version` → `10.0.x` or newer). The extension-block example in `Session07.ExtensionMethods` uses **C# 14**, which needs .NET 10.

```text
Session07/
├── dotnet-backend-session-07-notes.md     ← the study notes
├── Demo/                                  ← read and run: one project per topic
│   ├── Session07.Demo.slnx
│   ├── Session07.Enums/              notes §3   TaskStatus, switch, int/string conversions, TryParse traps, [Flags]
│   ├── Session07.Generics/           notes §4   object vs Box<T>, Duplicate<T>, Pair<,>, constraints, default(T)
│   ├── Session07.Collections/        notes §5   List, Dictionary, HashSet, Queue, Stack, IEnumerable parameters
│   ├── Session07.ExtensionMethods/   notes §6   Truncate, generic IEnumerable extensions, C# 14 extension members
│   ├── Session07.DelegatesLambdas/   notes §7   delegate types, Func/Action/Predicate, lambdas, LINQ, deferred execution
│   ├── Session07.AsyncAwait/         notes §8   Task<T>, await order, Task.WhenAll, exceptions, controller-style call
│   └── Session07.CommonMistakes/     notes §10  each mistake shown wrong ❌ and right ✅
└── Lab/                                   ← your turn: starters with TODOs
    ├── Session07.Lab.slnx
    ├── Session07.Lab/                notes §12  in-session lab: TaskStatus, Repository<T>, FilterByPredicate
    └── Session07.Assignment/         notes §13  assignment: in-memory task tracker
```

Each project keeps its types in feature folders (`Models/`, `Extensions/`, `Delegates/`, `Services/`, `Repositories/`), one type per file. No program reads keyboard input, so they all run with F5 in VS Code too.

## Visual Studio 2026

1. **File → Open → Project/Solution** → `Demo\Session07.Demo.slnx`.
2. In Solution Explorer, right-click a project (e.g. `Session07.Generics`) → **Set as Startup Project**.
3. **Ctrl+F5** to run, or **F9** on a line then **F5** to debug and step into methods with **F11**.
4. For the lab and the assignment, open `Lab\Session07.Lab.slnx` (a separate solution) and set `Session07.Lab` or `Session07.Assignment` as the startup project.

## VS Code

```bash
cd Session07/Demo
```

```bash
dotnet run --project Session07.Generics
```

Swap `Session07.Generics` for any other demo project. To debug, open the `Session07` folder (`code .`), open a `Program.cs`, set a breakpoint with **F9**, and press **F5** → **C#**.

For the lab and the assignment:

```bash
cd Session07/Lab
```

```bash
dotnet run --project Session07.Lab
```

```bash
dotnet run --project Session07.Assignment
```

## Build everything

```bash
dotnet build Demo/Session07.Demo.slnx
```

```bash
dotnet build Lab/Session07.Lab.slnx
```

Both should report **0 warnings, 0 errors**.
