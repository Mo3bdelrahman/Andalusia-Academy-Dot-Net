# Session 09 — Practice Projects

Code for **Session 09: HTTP Methods & Status Codes**.
Study notes: [`dotnet-backend-session-09-notes.md`](dotnet-backend-session-09-notes.md)
Lab and assignment walkthrough: [`Lab/dotnet-backend-session-09-lab.md`](Lab/dotnet-backend-session-09-lab.md)

Requires the **.NET 10 SDK** (`dotnet --version` → `10.0.x` or newer). Every project targets `net10.0`.

```text
Session09/
├── dotnet-backend-session-09-notes.md        ← the study notes
├── Demo/                                     ← read and run: one project per topic
│   ├── Session09.Demo.slnx
│   ├── Session09.HttpMethods/           notes §3      Web API (port 5090): GET/POST/PUT/PATCH/DELETE, PUT vs PATCH, 405
│   ├── Session09.Idempotency/           notes §4      console: retries of POST, PUT, DELETE, PATCH; Idempotency-Key
│   ├── Session09.StatusCodes/           notes §5      Web API (port 5091): 200 201 204 301 400 401 403 404 409 422 500 (+405, 415)
│   └── Session09.CommonMistakes/        notes §6 §9   Web API (port 5092): /api/wrong/… ❌ next to /api/right/… ✅
└── Lab/
    └── dotnet-backend-session-09-lab.md     notes §11 §12  broken controller to fix + ProductsController assignment (no solution code)
```

Each Web API has a **`.http` file** with every request from the notes. Send them **top to bottom**; restart the API to reset its in-memory data. `Session09.Idempotency` needs no input, so it runs with F5 in VS Code too.

## Visual Studio 2026

1. **File → Open → Project/Solution** → `Demo\Session09.Demo.slnx`.
2. In Solution Explorer, right-click a project (e.g. `Session09.HttpMethods`) → **Set as Startup Project**.
3. Pick the **http** profile in the toolbar, then **Ctrl+F5** to run, or **F9** on a line then **F5** to debug.
4. Open the project's `.http` file and click **Send request** above a request.

## VS Code

```bash
cd Session09/Demo
```

```bash
dotnet run --project Session09.HttpMethods
```

Leave it running, open `Session09.HttpMethods/Session09.HttpMethods.http`, and click **Send Request** (needs the *REST Client* extension), or use Postman. Stop it with **Ctrl+C**, then try the others:

```bash
dotnet run --project Session09.StatusCodes
```

```bash
dotnet run --project Session09.CommonMistakes
```

```bash
dotnet run --project Session09.Idempotency
```

To debug, open the `Session09` folder (`code .`), open a `.cs` file, set a breakpoint with **F9**, and press **F5** → **C#**.

## Lab and assignment

There is **no Lab solution** this session. Follow [`Lab/dotnet-backend-session-09-lab.md`](Lab/dotnet-backend-session-09-lab.md): paste the broken controller into a new project and fix it, then build the `ProductsController`.

## Build everything

```bash
dotnet build Demo/Session09.Demo.slnx
```

It should report **0 warnings, 0 errors**.
