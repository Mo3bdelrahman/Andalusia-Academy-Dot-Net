# Session 08 — Lab Notes: First TasksController & BooksApi

> **Course:** Backend Development with .NET — Andalusia Academy
> **Goes with:** [Session 08 study notes](../dotnet-backend-session-08-notes.md) · **Source deck:** <https://seifmansour.com/courses/dotnet-backend/8>
> This file walks you through the **in-session lab** and the **take-home assignment**, step by step. It gives you the structure, the method signatures and hints, **but not the solution code**: writing the method bodies is your job.

> ℹ️ Everything here targets **.NET 10** (`net10.0`). The finished behaviour you're aiming for is in the demo project [`Session08.TaskManagerApi`](../Demo/Session08.TaskManagerApi/Program.cs). Try on your own first, then compare.

---

## Contents

- [Before you start](#before-you-start)
- [Part 1 — In-session lab: First TasksController](#part-1--in-session-lab-first-taskscontroller)
- [Part 2 — Take-home assignment: BooksApi](#part-2--take-home-assignment-booksapi)
- [Troubleshooting](#troubleshooting)

---

## Before you start

| You need | Check |
|---|---|
| .NET 10 SDK | `dotnet --version` prints `10.0.x` |
| Your `TaskManagerApi` repository from [Session 02 §8](../../Session02/dotnet-backend-session-02-notes.md#8-creating-your-first-repository) | It builds with `dotnet build` |
| Postman, or the `.http` file in the project | [Session 02 §5](../../Session02/dotnet-backend-session-02-notes.md#5-postman--api-testing) |

> ℹ️ If your Session 02 project was created **without** `--use-controllers`, it has no `Controllers` folder and its `Program.cs` has no `AddControllers()` / `MapControllers()`. Either add those two lines yourself, or create the project again with the command in Step 1 ([notes §3.1](../dotnet-backend-session-08-notes.md#31-create-the-project)).

**Work on a branch** (the course's branch strategy, [Session 02 §7.4](../../Session02/dotnet-backend-session-02-notes.md#74-branch-strategy-for-the-course)):

```bash
git switch -c feature/session-08-tasks-controller
```

---

## Part 1 — In-session lab: First TasksController

**Time on the agenda:** 40 minutes. **No database yet** — that arrives in Session 14.

### Acceptance criteria

- [ ] A `TaskItem` entity with `Id`, `Title`, `IsCompleted`, `CreatedAt`.
- [ ] `GET /api/tasks` returns all tasks as a JSON array — **200 OK**.
- [ ] `GET /api/tasks/{id}` returns one task — **200 OK**, or **404 Not Found** for a missing id.
- [ ] `POST /api/tasks` creates a task from the request body — **201 Created** with a `Location` header pointing to `/api/tasks/{newId}`.
- [ ] All three endpoints tested end-to-end in **Postman**.

### What you'll build

```mermaid
flowchart TD
    ROOT["TaskManagerApi.Api"] --> C["Controllers/<br/>TasksController.cs"]
    ROOT --> S["Services/<br/>TaskService.cs"]
    S --> SI["Interfaces/<br/>ITaskService.cs"]
    ROOT --> R["Repositories/<br/>TaskRepository.cs"]
    R --> RI["Interfaces/<br/>ITaskRepository.cs"]
    ROOT --> M["Models/"]
    M --> E["Entities/<br/>TaskItem.cs"]
    M --> D["DTOs/<br/>empty for now"]
    ROOT --> P["Program.cs<br/>2 registrations"]
```

And how a request flows through it:

```mermaid
flowchart LR
    PM["Postman"] -->|"POST /api/tasks"| CT["TasksController<br/>Create(task)"]
    CT -->|"ITaskService"| SV["TaskService<br/>Create(task)"]
    SV -->|"ITaskRepository"| RP["TaskRepository<br/>Add(task)"]
    RP -->|"static List"| DATA[("tasks")]
    RP -->|"task with Id"| SV
    SV --> CT
    CT -->|"201 + Location"| PM
```

> ℹ️ The deck says the `static List<TaskItem>` can live **inside the service** this session. Putting it in a repository (as below) gives each layer a job and is what the course does from Session 14. Either is accepted unless the instructor says otherwise.

### Step 1 — The project and folders

If you're starting fresh:

```bash
dotnet new webapi -n TaskManagerApi.Api --use-controllers
```

Then:

1. **Delete** `Controllers/WeatherForecastController.cs` and `WeatherForecast.cs`, and the `/weatherforecast/` request in the `.http` file ([notes §3.5](../dotnet-backend-session-08-notes.md#35-delete-the-sample)).
2. **Create the folders:** `Services/Interfaces`, `Repositories/Interfaces`, `Models/Entities`, `Models/DTOs` (Solution Explorer → right-click → **Add → New Folder**, or the Explorer panel in VS Code).
3. Build once: `dotnet build` should report **0 errors**.

### Step 2 — The entity (given in the deck)

```csharp
// Models/Entities/TaskItem.cs
namespace TaskManagerApi.Api.Models.Entities;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

### Step 3 — The repository (data access only)

```csharp
// Repositories/Interfaces/ITaskRepository.cs
public interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(int id);
    TaskItem Add(TaskItem task);
}

// Repositories/TaskRepository.cs
public class TaskRepository : ITaskRepository
{
    // TODO: a static List<TaskItem> with 2–3 seeded tasks
    // TODO: GetAll   → return the list
    // TODO: GetById  → the task with that id, or null
    // TODO: Add      → give the task the next id, add it, return it
}
```

### Step 4 — The service (business logic)

```csharp
// Services/Interfaces/ITaskService.cs
public interface ITaskService
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(int id);
    TaskItem Create(TaskItem task);
}

// Services/TaskService.cs
public class TaskService : ITaskService
{
    // TODO: a private readonly ITaskRepository field + a constructor that receives it
    // TODO: GetAll / GetById → ask the repository
    // TODO: Create → the SERVER decides: set CreatedAt, set IsCompleted = false, then save through the repository
}
```

### Step 5 — Register the services

```csharp
// Program.cs — between AddControllers() and builder.Build()
// TODO: register ITaskService → TaskService as Scoped
// TODO: register ITaskRepository → TaskRepository as Scoped
```

```mermaid
flowchart LR
    A["builder.Services.AddControllers()"] --> B["AddScoped… ITaskService"]
    B --> C["AddScoped… ITaskRepository"]
    C --> D["builder.Build()"]
    D --> E["…pipeline…<br/>app.MapControllers()"]
```

### Step 6 — The controller (HTTP only)

```csharp
// Controllers/TasksController.cs
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    // TODO: private readonly ITaskService field + constructor injection

    [HttpGet]
    public IActionResult GetAll()
    {
        // TODO: 200 with every task
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        // TODO: 404 if the service returns null, otherwise 200 with the task
    }

    [HttpPost]
    public IActionResult Create([FromBody] TaskItem task)
    {
        // TODO: (optional) 400 if the title is empty
        // TODO: create it through the service
        // TODO: 201 with a Location header that points to GetById
    }
}
```

What each action must decide:

```mermaid
flowchart TD
    G1["GetAll()"] --> G1R["Ok(…) → 200"]
    G2["GetById(id)"] --> G2Q{"service returned<br/>null?"}
    G2Q -->|"yes"| G2N["NotFound() → 404"]
    G2Q -->|"no"| G2O["Ok(task) → 200"]
    P["Create(task)"] --> PQ{"title empty?"}
    PQ -->|"yes"| PB["BadRequest() → 400"]
    PQ -->|"no"| PC["CreatedAtAction(…) → 201"]
```

### Step 7 — Run and test

```bash
dotnet run
```

The console prints the URL, e.g. `Now listening on: http://localhost:5xxx` (your port comes from `Properties/launchSettings.json`). Send these, **in this order**, in Postman or your `.http` file:

| # | Request | Body | Expected status | Check |
|---|---|---|---|---|
| 1 | `GET /api/tasks` | — | **200** | JSON array of your seeded tasks, camelCase names |
| 2 | `GET /api/tasks/1` | — | **200** | one task |
| 3 | `GET /api/tasks/999` | — | **404** | not 200, not 500 |
| 4 | `POST /api/tasks` | `{"title":"Write the first controller"}` | **201** | `Location` header ends with `/api/Tasks/{newId}`; body has the new `id` and a `createdAt` |
| 5 | `GET` the `Location` URL from #4 | — | **200** | the task you just created |
| 6 | `GET /api/tasks` | — | **200** | one more task than in #1 |
| 7 | `POST /api/tasks` | `{"title":""}` | **400** | only if you did the optional check |

```mermaid
flowchart LR
    T1["Test 1:<br/>GET all<br/>200"] --> T3["Test 3:<br/>GET 999<br/>404"]
    T3 --> T4["Test 4:<br/>POST<br/>201 + Location"]
    T4 --> T5["Test 5:<br/>GET Location<br/>200"]
    T5 --> T6["Test 6:<br/>GET all<br/>one more"]
```

**In Postman:** for the POST choose **Body → raw → JSON**. After sending, open the **Headers** tab of the response to see `Location`. Save the requests in a collection called `TaskManagerApi` — you'll extend it in Session 09.

### Hints

| Requirement | Hint |
|---|---|
| Seeded data | A collection expression: `private static readonly List<TaskItem> _tasks = [ new() { Id = 1, … }, … ];` ([notes §7.2](../dotnet-backend-session-08-notes.md#72-the-taskitem-entity)) |
| Why `static`? | The repository is Scoped: a new object per request. A non-static list would be empty again on the next request ([notes §6.4](../dotnet-backend-session-08-notes.md#64-service-lifetimes)). |
| Next id | `_tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1` (LINQ, Session 07) |
| Find by id | `FirstOrDefault(t => t.Id == id)` returns `null` when nothing matches |
| Registration | `builder.Services.AddScoped<IInterface, Class>();` before `Build()` ([notes §6.6](../dotnet-backend-session-08-notes.md#66-registering-services-in-programcs)) |
| 404 | `return NotFound();` |
| 201 + Location | `CreatedAtAction(nameof(GetById), new { id = … }, …)` ([notes §7.4](../dotnet-backend-session-08-notes.md#74-returning-the-right-status-code)) |
| `async` actions | If you name it `GetByIdAsync`, `nameof(GetByIdAsync)` fails with *No route matches the supplied values*. Keep the name `GetById`. |

### Self-check

- [ ] The controller has **no** `new`, no list, no `if` about business rules — only HTTP.
- [ ] The service has **no** `Ok()`, `NotFound()`, `HttpContext` — it knows nothing about HTTP.
- [ ] Every dependency is an **interface** in a **constructor**.
- [ ] `dotnet build` → **0 warnings, 0 errors**.
- [ ] Commit and push: `git add .` → `git commit -m "Add TasksController with GET and POST"` → `git push`.

---

## Part 2 — Take-home assignment: BooksApi

Create a **new** .NET Web API project called **`BooksApi`** that applies the layered architecture and dependency injection from this session.

### Acceptance criteria

- [ ] The project follows the folder structure: `Controllers/`, `Services/Interfaces/`, `Repositories/Interfaces/`, `Models/Entities/`.
- [ ] A `Book` entity with `Id` (int), `Title` (string), `Author` (string), and `Year` (int).
- [ ] An `IBooksService` interface with `GetAll()` and `GetById(int id)`, and a concrete in-memory `BooksService` implementation.
- [ ] A `BooksController` with `GET /api/books` and `GET /api/books/{id}` (**404** if not found).
- [ ] `BooksService` registered as **Scoped** in `Program.cs` and injected into the controller via the constructor.

**Bonus:** add a `POST /api/books` endpoint that creates a new book and returns **201 Created** with a `Location` header pointing to the new resource.

> ℹ️ The criteria require a `Repositories/Interfaces/` folder but name no repository. You can keep the list in `BooksService` (what the criteria describe), or add an `IBooksRepository` + `BooksRepository` to give that folder a job. Ask the instructor which they expect.

### What you'll build

```mermaid
flowchart TD
    ROOT["BooksApi"] --> C["Controllers/<br/>BooksController.cs"]
    ROOT --> S["Services/<br/>BooksService.cs"]
    S --> SI["Interfaces/<br/>IBooksService.cs"]
    ROOT --> R["Repositories/"]
    R --> RI["Interfaces/<br/>(optional repository)"]
    ROOT --> M["Models/"]
    M --> E["Entities/<br/>Book.cs"]
    ROOT --> P["Program.cs<br/>AddScoped IBooksService"]
```

```mermaid
flowchart LR
    REQ["GET /api/books/{id}"] --> BC["BooksController"]
    BC -->|"IBooksService<br/>(Scoped)"| BS["BooksService"]
    BS -->|"Book or null"| BC
    BC --> Q{"null?"}
    Q -->|"yes"| N["404"]
    Q -->|"no"| O["200 + book"]
```

### Steps

1. Create the project **outside** your `TaskManagerApi` folder:

   ```bash
   dotnet new webapi -n BooksApi --use-controllers
   ```

2. Delete the WeatherForecast sample. Create the four folders.
3. Write `Models/Entities/Book.cs` with the four properties.
4. Write `IBooksService` with `GetAll()` and `GetById(int id)`.
5. Write `BooksService` with a `static List<Book>` of 3–5 books, implementing the interface.
6. Register it **Scoped** in `Program.cs`.
7. Write `BooksController` with constructor injection and the two GET actions.
8. Run it and test (table below). Bonus: add POST.
9. `git init`, commit, push to a new GitHub repository.

### Skeletons

```csharp
// Models/Entities/Book.cs
public class Book
{
    // TODO: Id (int), Title (string), Author (string), Year (int)
    //       give the strings a default value (= string.Empty) to avoid nullable warnings
}

// Services/Interfaces/IBooksService.cs
public interface IBooksService
{
    // TODO: GetAll() and GetById(int id) — what should GetById return when there is no such book?
}

// Services/BooksService.cs
public class BooksService : IBooksService
{
    // TODO: static List<Book> with a few books
    // TODO: implement both methods
}

// Controllers/BooksController.cs
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    // TODO: inject IBooksService through the constructor
    // TODO: [HttpGet]        → 200 with every book
    // TODO: [HttpGet("{id}")] → 200 with the book, or 404
    // BONUS: [HttpPost]      → 201 with a Location header
}
```

### Test checklist

| # | Request | Expected status | Check |
|---|---|---|---|
| 1 | `GET /api/books` | **200** | JSON array; property names `id`, `title`, `author`, `year` |
| 2 | `GET /api/books/1` | **200** | one book |
| 3 | `GET /api/books/999` | **404** | not 200 with `null`, not 500 |
| 4 | `GET /api/books/abc` | **400** | automatic, from `[ApiController]` (with `{id:int}` it's **404**) |
| 5 | Bonus: `POST /api/books` `{"title":"Clean Code","author":"Robert C. Martin","year":2008}` | **201** | `Location` header; body has the new `id` |
| 6 | Bonus: `GET` the `Location` URL | **200** | the new book |

### Hints

| Requirement | Hint |
|---|---|
| Folder structure | Namespaces follow folders: `BooksApi.Services.Interfaces`, `BooksApi.Models.Entities` |
| `GetById` return type | `Book?` — `null` means "not found", and the controller turns that into 404 |
| Scoped registration | `builder.Services.AddScoped<IBooksService, BooksService>();` |
| Constructor injection | The constructor parameter type is **`IBooksService`**, not `BooksService` ([notes §6.7](../dotnet-backend-session-08-notes.md#67-constructor-injection)) |
| Bonus id | The **server** picks the id: ignore any `id` the client sends |
| Bonus 201 | Same pattern as the lab's `CreatedAtAction(nameof(GetById), …)` |

### How to run it

- **Visual Studio 2026:** open `BooksApi.csproj` (or a solution with it), pick the **http** profile, **Ctrl+F5**. Use the `.http` file or Postman.
- **VS Code:** `dotnet run` in the `BooksApi` folder; **F5** → **C#** to debug. Send requests with the REST Client extension or Postman.

---

## Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| Every URL returns **404** | `app.MapControllers()` missing, or wrong URL (`/api/task` vs `/api/tasks`) | Check `Program.cs` and the `[Route]` |
| App crashes at startup: *does not have an attribute route* | `[ApiController]` without `[Route(...)]` | Add `[Route("api/[controller]")]` |
| *Unable to resolve service for type 'ITaskService'* | Service not registered | `AddScoped<ITaskService, TaskService>()` |
| *Unable to resolve service for type 'TaskService'* | Constructor asks for the class, the interface was registered | Use the interface in the constructor |
| *The service collection cannot be modified because it is read-only* | A registration after `builder.Build()` | Move it above `Build()` |
| POST works, GET all doesn't show the new item | The list isn't `static` in a Scoped class | Make it `static` |
| POST returns **500** *No route matches the supplied values* | `nameof(...)` names an action that doesn't exist (e.g. `GetByIdAsync`) | `nameof(GetById)` |
| POST returns **415 Unsupported Media Type** | Body not sent as JSON | Postman: **Body → raw → JSON** |
| GET for a missing id returns **204** | You wrote `return Ok(task);` with `task == null` | Check for `null` and return `NotFound()` |
| `warn: Failed to determine the https port for redirect.` | Running the **http** profile | Harmless ([notes §2.1](../dotnet-backend-session-08-notes.md#21-running-a-web-api)) |
