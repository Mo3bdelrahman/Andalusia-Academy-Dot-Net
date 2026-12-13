# Sessions 11 & 12 — Practice Projects

Code for **Session 11: API Versioning** and **Session 12: Pagination, Filtering & Sorting**, in one folder.
Study notes: [`dotnet-backend-session-11-12-notes.md`](dotnet-backend-session-11-12-notes.md)
Labs and assignments walkthrough: [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md)

Requires the **.NET 10 SDK** (`dotnet --version` → `10.0.x` or newer). Every project targets `net10.0`. `Session11.Versioning` uses the **Asp.Versioning.Mvc 10.2.1** NuGet packages; `dotnet build` downloads them.

```text
Session11-12/
├── dotnet-backend-session-11-12-notes.md      ← the study notes (both sessions)
├── Demo/                                      ← read and run: one project per topic
│   ├── Session11-12.Demo.slnx
│   ├── Session11.Versioning/          notes §3–§6    Web API (port 5110): v1/v2 users, query + header versions, deprecation + sunset headers
│   ├── Session12.Pagination/          notes §8–§10   Web API (port 5111): PaginationParams, PagedResult<T>, the offset problem, 🆕 cursor paging
│   ├── Session12.FilteringSorting/    notes §11      Web API (port 5112): TaskFilterParams, search + filter + whitelisted sort + paging
│   └── Session12.CommonMistakes/      notes §13      Web API (port 5113): /api/wrong/… ❌ next to /api/right/… ✅
└── Lab/
    └── dotnet-backend-session-11-12-lab.md   notes §15–§18  both labs + both assignments (no solution code)
```

Each Web API has a **`.http` file** with every request from the notes. Send them **top to bottom**; restart the API to reset its in-memory data. In `Session11.Versioning`, read the **response headers** (`api-supported-versions`, `Deprecation`, `Sunset`…), not just the body.

## Visual Studio 2026

1. **File → Open → Project/Solution** → `Demo\Session11-12.Demo.slnx`.
2. In Solution Explorer, right-click a project (e.g. `Session11.Versioning`) → **Set as Startup Project**.
3. Pick the **http** profile in the toolbar, then **Ctrl+F5** to run, or **F9** on a line then **F5** to debug.
4. Open the project's `.http` file and click **Send request** above a request.

## VS Code

```bash
cd Session11-12/Demo
```

```bash
dotnet run --project Session11.Versioning
```

Leave it running, open `Session11.Versioning/Session11.Versioning.http`, and click **Send Request** (needs the *REST Client* extension), or use Postman. Stop it with **Ctrl+C**, then try the others:

```bash
dotnet run --project Session12.Pagination
```

```bash
dotnet run --project Session12.FilteringSorting
```

```bash
dotnet run --project Session12.CommonMistakes
```

To debug, open the `Session11-12` folder (`code .`), open a `.cs` file, set a breakpoint with **F9**, and press **F5** → **C#**.

## Labs and assignments

There is **no Lab solution** for these sessions. Follow [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md): the Session 11 lab in a new `UsersApi` project, then versioning, pagination, filtering and sorting in your own Task API.

## Build everything

```bash
dotnet build Demo/Session11-12.Demo.slnx
```

It should report **0 warnings, 0 errors**.
