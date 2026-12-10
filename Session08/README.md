# Session 08 — Practice Projects

Code for **Session 08: First .NET Web API & Project Architecture**.
Study notes: [`dotnet-backend-session-08-notes.md`](dotnet-backend-session-08-notes.md)
Lab and assignment walkthrough: [`Lab/dotnet-backend-session-08-lab.md`](Lab/dotnet-backend-session-08-lab.md)

Requires the **.NET 10 SDK** (`dotnet --version` → `10.0.x` or newer). Every project targets `net10.0`.

```text
Session08/
├── dotnet-backend-session-08-notes.md        ← the study notes
├── Demo/                                     ← read and run: one project per topic
│   ├── Session08.Demo.slnx
│   ├── Session08.TaskManagerApi/        notes §3 §5 §7  Web API (port 5080): Controllers → Services → Repositories, DI, GET/GET{id}/POST
│   ├── Session08.Middleware/            notes §4        Web app (port 5081): middleware in/out order, short-circuit 401, Map + Run
│   ├── Session08.DependencyInjection/   notes §6        console: DI chain, swapping an implementation, lifetimes, captive dependency
│   └── Session08.CommonMistakes/        notes §9        console: each mistake shown wrong ❌ and right ✅
└── Lab/
    └── dotnet-backend-session-08-lab.md     notes §11 §13  lab + assignment steps, hints and test checklists (no solution code)
```

The two Web API projects each have a **`.http` file** with every request from the notes. The two console projects need no input, so they run with F5 in VS Code too.

## Visual Studio 2026

1. **File → Open → Project/Solution** → `Demo\Session08.Demo.slnx`.
2. In Solution Explorer, right-click a project (e.g. `Session08.TaskManagerApi`) → **Set as Startup Project**.
3. Pick the **http** profile in the toolbar, then **Ctrl+F5** to run, or **F9** on a line then **F5** to debug.
4. For the Web APIs, open the project's `.http` file and click **Send request** above a request.

## VS Code

```bash
cd Session08/Demo
```

```bash
dotnet run --project Session08.TaskManagerApi
```

Leave it running, open `Session08.TaskManagerApi/Session08.TaskManagerApi.http`, and click **Send Request** (needs the *REST Client* extension), or use Postman. Stop the app with **Ctrl+C**.

```bash
dotnet run --project Session08.Middleware
```

Send the requests in `Session08.Middleware.http` one at a time and **watch the app's console**.

```bash
dotnet run --project Session08.DependencyInjection
```

To debug, open the `Session08` folder (`code .`), open a `.cs` file, set a breakpoint with **F9**, and press **F5** → **C#**.

## Lab and assignment

There is **no Lab solution** this session. Follow [`Lab/dotnet-backend-session-08-lab.md`](Lab/dotnet-backend-session-08-lab.md) and build the lab in your own `TaskManagerApi` repository and the assignment in a new `BooksApi` project.

## Build everything

```bash
dotnet build Demo/Session08.Demo.slnx
```

It should report **0 warnings, 0 errors**.
