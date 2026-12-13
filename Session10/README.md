# Session 10 — Practice Projects

Code for **Session 10: Error Handling & Clean Error Responses**.
Study notes: [`dotnet-backend-session-10-notes.md`](dotnet-backend-session-10-notes.md)
Lab and assignment walkthrough: [`Lab/dotnet-backend-session-10-lab.md`](Lab/dotnet-backend-session-10-lab.md)

Requires the **.NET 10 SDK** (`dotnet --version` → `10.0.x` or newer). Every project targets `net10.0`.

```text
Session10/
├── dotnet-backend-session-10-notes.md          ← the study notes
├── Demo/                                       ← read and run: one project per topic
│   ├── Session10.Demo.slnx
│   ├── Session10.ErrorResponses/           notes §3 §4   Web API (port 5100): bad vs good errors, ProblemDetails fields, extensions
│   ├── Session10.GlobalExceptionMiddleware/notes §5 §6   Web API (port 5101): the deck's middleware (fixed) + domain exceptions thrown by the service
│   ├── Session10.ExceptionHandler/         notes §7      Web API (port 5102): 🆕 AddProblemDetails + IExceptionHandler + UseExceptionHandler
│   ├── Session10.ValidationErrors/         notes §8      Web API (port 5103): automatic 400, the deck's factory vs a better one, CustomizeProblemDetails
│   └── Session10.CommonMistakes/           notes §10     Web API (port 5104): /api/wrong/… ❌ next to /api/right/… ✅
└── Lab/
    └── dotnet-backend-session-10-lab.md       notes §12 §13  lab steps + assignment (no solution code)
```

Each Web API has a **`.http` file** with every request from the notes. Send them **top to bottom**; restart the API to reset its in-memory data. **Watch the terminal** where the API runs: unexpected errors are logged there with the full stack trace, while the client only gets a short message and a `traceId`.

## Visual Studio 2026

1. **File → Open → Project/Solution** → `Demo\Session10.Demo.slnx`.
2. In Solution Explorer, right-click a project (e.g. `Session10.GlobalExceptionMiddleware`) → **Set as Startup Project**.
3. Pick the **http** profile in the toolbar, then **Ctrl+F5** to run, or **F9** on a line then **F5** to debug.
4. Open the project's `.http` file and click **Send request** above a request.

## VS Code

```bash
cd Session10/Demo
```

```bash
dotnet run --project Session10.GlobalExceptionMiddleware
```

Leave it running, open `Session10.GlobalExceptionMiddleware/Session10.GlobalExceptionMiddleware.http`, and click **Send Request** (needs the *REST Client* extension), or use Postman. Stop it with **Ctrl+C**, then try the others:

```bash
dotnet run --project Session10.ErrorResponses
```

```bash
dotnet run --project Session10.ExceptionHandler
```

```bash
dotnet run --project Session10.ValidationErrors
```

```bash
dotnet run --project Session10.CommonMistakes
```

To debug, open the `Session10` folder (`code .`), open a `.cs` file, set a breakpoint with **F9**, and press **F5** → **C#**.

## Lab and assignment

There is **no Lab solution** this session. Follow [`Lab/dotnet-backend-session-10-lab.md`](Lab/dotnet-backend-session-10-lab.md): add the exceptions and the middleware to your own Task API from Session 08/09, then finish the assignment.

## Build everything

```bash
dotnet build Demo/Session10.Demo.slnx
```

It should report **0 warnings, 0 errors**.
