# Sessions 11 & 12 — Lab Notes: Versioning, Pagination, Filtering & Sorting

> **Course:** Backend Development with .NET — Andalusia Academy
> **Goes with:** [Sessions 11 & 12 study notes](../dotnet-backend-session-11-12-notes.md) · **Source decks:** <https://seifmansour.com/courses/dotnet-backend/11> · <https://seifmansour.com/courses/dotnet-backend/12>
> This file walks you through **both in-session labs** and **both take-home assignments**. It gives you the structure, skeletons with `// TODO`, the tests and hints, **but not the finished code**: that's your job.

> ℹ️ Everything here targets **.NET 10** (`net10.0`) and **Asp.Versioning 10.2.1**. Look at [`Session11.Versioning`](../Demo/Session11.Versioning/Program.cs) and [`Session12.FilteringSorting`](../Demo/Session12.FilteringSorting/Services/TaskService.cs) if you get stuck, but try on your own first.

---

## Contents

- [Before you start](#before-you-start)
- [Part 1 — Session 11 lab: Evolve a UserController from v1 to v2](#part-1--session-11-lab-evolve-a-usercontroller-from-v1-to-v2)
- [Part 2 — Session 12 lab: Paginated task list endpoint](#part-2--session-12-lab-paginated-task-list-endpoint)
- [Part 3 — Session 11 assignment: Versioned Task API](#part-3--session-11-assignment-versioned-task-api)
- [Part 4 — Session 12 assignment: Composable task list](#part-4--session-12-assignment-composable-task-list)
- [Troubleshooting](#troubleshooting)

---

## Before you start

| You need | Check |
|---|---|
| .NET 10 SDK | `dotnet --version` prints `10.0.x` or newer |
| Your Task API from Session 10 (with the exception middleware) | It runs and `GET /api/tasks/999` returns a 404 ProblemDetails |
| Postman, or a `.http` file | [Session 02 §5](../../Session02/dotnet-backend-session-02-notes.md#5-postman--api-testing) |

```bash
git switch -c feature/session-11-versioning
```

(Use `feature/session-12-pagination` for Parts 2 and 4.)

---

## Part 1 — Session 11 lab: Evolve a UserController from v1 to v2

**Time on the agenda:** 30 minutes. Do it in a **new** project so your Task API stays clean:

```bash
dotnet new webapi -n UsersApi --use-controllers
```

Delete the WeatherForecast sample. Start with this v1 controller, which is the "before" state:

```csharp
// Controllers/UserController.cs — the starting point, no versioning yet
[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult Get(int id) => Ok(new { id, name = "Ahmed Hassan" });
}
```

### Step 1 — Install the packages

```bash
dotnet add package Asp.Versioning.Mvc
```

```bash
dotnet add package Asp.Versioning.Mvc.ApiExplorer
```

### Step 2 — Configure versioning

```csharp
// Program.cs
using Asp.Versioning;

// TODO: builder.Services.AddApiVersioning(options => { … })
//         - DefaultApiVersion = 1.0
//         - ReportApiVersions = true
//         - ApiVersionReader = a URL segment reader
// TODO: .AddMvc()
// TODO: .AddApiExplorer(options => { GroupNameFormat …, SubstituteApiVersionInUrl … })
// HINT: notes §5.2 shows the version that builds with 0 warnings
```

### Step 3 — Two controllers

```csharp
// Controllers/UsersV1Controller.cs
// TODO: [ApiController], [ApiVersion("1.0")], [Route("api/v{version:apiVersion}/users")]
// TODO: GET {id} → { id, name }        (exactly the old shape)

// Controllers/UsersV2Controller.cs
// TODO: [ApiVersion("2.0")], same route template
// TODO: GET {id} → { id, firstName, lastName, email, createdAt }
// HINT: delete the old UserController, or its route "api/users" stays alive without a version
```

### Step 4–6 — Test it

| # | Request | Expect |
|---|---|---|
| 1 | `GET /api/v1/users/1` | 200 `{ "id": 1, "name": "Ahmed Hassan" }` |
| 2 | `GET /api/v2/users/1` | 200 with `id`, `firstName`, `lastName`, `email`, `createdAt` |
| 3 | (headers of 1 and 2) | `api-supported-versions: 1.0, 2.0` |
| 4 | `GET /api/v3/users/1` | 404 |
| 5 | **Stretch:** `Deprecated = true` on v1, then request 1 again | `api-deprecated-versions: 1.0` (and `api-supported-versions: 2.0`) |

```mermaid
flowchart LR
    S["UserController<br/>api/users"] --> P["Install +<br/>configure"]
    P --> V["V1 + V2<br/>controllers"]
    V --> T["Tests 1-4"]
    T --> D["Stretch:<br/>deprecate v1"]
```

---

## Part 2 — Session 12 lab: Paginated task list endpoint

**Time on the agenda:** 35 minutes, in **your Task API**. Seed at least 30 tasks so paging is visible (some titles containing "meeting", some completed).

### Step 1 — `Models/PaginationParams.cs`

```csharp
public class PaginationParams
{
    // TODO: const MaxPageSize = 100
    // TODO: Page (default 1)
    // TODO: PageSize (default 20) with a setter that caps it at MaxPageSize
    // HINT: also stop 0 and negative values — notes §9.1 shows what they do otherwise
}
```

### Step 2 — `Models/PagedResult.cs`

```csharp
public class PagedResult<T>
{
    // TODO: Data, Page, PageSize, TotalCount
    // TODO: computed TotalPages, HasNextPage, HasPreviousPage   (get-only, =>)
    // HINT: (int)Math.Ceiling((double)TotalCount / PageSize)
}
```

### Step 3 — `Models/TaskFilterParams.cs`

```csharp
public class TaskFilterParams : PaginationParams
{
    // TODO: string? Search, bool? IsCompleted, string? SortBy = "createdAt", string? Order = "asc"
    // HINT: bool? — not bool — or "no filter" silently becomes "isCompleted=false"
}
```

### Step 4 — `TaskService.GetAll`

```csharp
public PagedResult<TaskItem> GetAll(TaskFilterParams filters)
{
    var query = /* TODO: your tasks */ .AsQueryable();

    // TODO 1: filters — one Where per filter, only if the client sent it
    // TODO 2: count — BEFORE paging
    // TODO 3: sort — through a whitelist dictionary, then ThenBy(Id)
    // TODO 4: page — Skip((Page - 1) * PageSize).Take(PageSize)
    // TODO 5: return a PagedResult<TaskItem>
    // HINT: Dictionary<string, Expression<Func<TaskItem, object>>> — Func<…> gives CS0266 (notes §11.4)
}
```

### Step 5 — The controller

```csharp
[HttpGet]
public IActionResult GetAll(/* TODO: [FromQuery] TaskFilterParams filters */) => /* TODO */;
```

### Step 6 — Test it

| # | Request | Check |
|---|---|---|
| 1 | `GET /api/tasks` | 20 items (or all, if you have fewer), `page: 1`, `pageSize: 20` |
| 2 | `GET /api/tasks?page=2&pageSize=5` | 5 items, `hasPreviousPage: true` |
| 3 | `GET /api/tasks?pageSize=1000` | `pageSize: 100` |
| 4 | `GET /api/tasks?isCompleted=true` | only completed; `totalCount` = how many are completed |
| 5 | `GET /api/tasks?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title` | ≤ 5 items, all match, sorted by title; `totalCount` = **all** matches |
| 6 | `GET /api/tasks?sortBy=whatever` | 200, default order |

```mermaid
flowchart LR
    F["Filter"] --> C["Count"]
    C --> S["Sort<br/>whitelist"]
    S --> P["Page<br/>Skip/Take"]
    P --> R["PagedResult"]
```

---

## Part 3 — Session 11 assignment: Versioned Task API

### What to build

| Requirement | Where |
|---|---|
| `Asp.Versioning.Mvc` configured, default version 1.0 | `Program.cs` |
| `TasksV1Controller`: `id`, `title`, `isCompleted` | `Controllers/` |
| `TasksV2Controller`: `id`, `title`, `status` (`"pending"` / `"in-progress"` / `"completed"`), `dueDate`, `createdAt` | `Controllers/`, a v2 response DTO |
| v1 `Deprecated = true` | `[ApiVersion("1.0", Deprecated = true)]` |

### Acceptance criteria

- [ ] `GET /api/v1/tasks` returns the old shape and includes `api-deprecated-versions: 1.0` in the response headers.
- [ ] `GET /api/v2/tasks` returns the new shape with the `status` field.
- [ ] Both versions work simultaneously — neither breaks the other.
- [ ] Response headers include `api-supported-versions: 1.0, 2.0` on every response.

> ℹ️ Once v1 is deprecated, Asp.Versioning sends `api-supported-versions: 2.0` + `api-deprecated-versions: 1.0` (see [notes §6.1](../dotnet-backend-session-11-12-notes.md#61-mark-a-version-deprecated)). Check with the instructor which headers they expect.

**Bonus:** a custom middleware that adds a `Sunset` header (one year from today) whenever the requested version is deprecated.

### Skeleton and hints

```csharp
// Models/TaskV2Response.cs
// TODO: a record/class with Id, Title, Status (string), DueDate (DateTime?), CreatedAt

// Controllers/TasksV2Controller.cs
// TODO: map each TaskItem to TaskV2Response
// HINT: where does "status" come from? Your TaskItem has IsCompleted — decide how you get "in-progress"
//       (a new property on TaskItem is fine; v1 must still return isCompleted)
```

| Requirement | Hint |
|---|---|
| Both controllers use the same service | v2 only changes the **shape** of the response, not the business logic |
| Don't break v1 | Never touch `TasksV1Controller`'s response shape. Keep your Postman v1 requests and run them after every change |
| Bonus: the requested version | `HttpContext.GetRequestedApiVersion()` (namespace `Asp.Versioning`) |
| Bonus: is it deprecated? | Compare with a list you keep, or read the `api-deprecated-versions` header **after** `await next(context)`… but headers must be set **before** the response starts: use `context.Response.OnStarting(...)` |
| Bonus without a middleware | `options.Policies.Sunset(1.0).Effective(...)` ([notes §6.2](../dotnet-backend-session-11-12-notes.md#62--sunset-and-deprecation-headers-with-policies)) — try it after writing the middleware |

```mermaid
flowchart LR
    S["TaskService<br/>one logic"] --> V1["TasksV1Controller<br/>id, title, isCompleted"]
    S --> V2["TasksV2Controller<br/>id, title, status<br/>dueDate, createdAt"]
    V1 --> H["api-deprecated-versions<br/>bonus: Sunset"]
```

### Postman checklist

| Request | Status | Headers to check |
|---|---|---|
| `GET /api/v1/tasks` | 200 | `api-deprecated-versions: 1.0` (bonus: `Sunset`) |
| `GET /api/v2/tasks` | 200 | `api-supported-versions` |
| `GET /api/v1/tasks/999` | 404 ProblemDetails | (Session 10 still works) |
| `GET /api/v3/tasks` | 404 | |

---

## Part 4 — Session 12 assignment: Composable task list

### What to build

| Requirement | Where |
|---|---|
| `PaginationParams`, `PagedResult<T>`, `TaskFilterParams` | `Models/` (done in Part 2) |
| `TaskService.GetAll(TaskFilterParams)` → `PagedResult<TaskItem>` | `Services/` |
| Sort whitelist dictionary; unknown `sortBy` → default (or 400) | `Services/` |
| `[FromQuery] TaskFilterParams` in the controller | `Controllers/` |

### Acceptance criteria

- [ ] The response always includes `totalCount`, `totalPages`, `hasNextPage` and `hasPreviousPage`.
- [ ] `pageSize` is capped at 100 regardless of what the client sends.
- [ ] `?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title` returns correct results and correct metadata.
- [ ] Passing an unknown `sortBy` value does not crash — it falls back to the default sort.

**Bonus:** `CreatedAfter` and `CreatedBefore` date filters in `TaskFilterParams`, applied in the service. A date range combined with search and pagination must still return the correct `totalCount`.

### Hints

| Requirement | Hint |
|---|---|
| `?sortBy=Title` and `?order=DESC` | `new Dictionary<…>(StringComparer.OrdinalIgnoreCase)` and `string.Equals(…, StringComparison.OrdinalIgnoreCase)` |
| Unknown `sortBy` | `TryGetValue` → if false, use the `createdAt` selector (don't skip sorting) |
| Stable pages | `.ThenBy(t => t.Id)` after the main sort |
| Correct `totalCount` | `Count()` after **all** filters, before `Skip`/`Take` |
| Bonus: date filters | Two more `if (… .HasValue) query = query.Where(…)` lines — **before** the count |
| Bonus: inclusive or exclusive? | Decide whether `createdBefore=2026-03-01` includes that day, and write it in a comment |
| Should v1 and v2 both get paging? | Adding optional query parameters is non-breaking ([notes §3.3](../dotnet-backend-session-11-12-notes.md#33-breaking-vs-non-breaking-changes)), but changing v1's response from an **array** to a `PagedResult` object **is** breaking. Add paging to **v2** (or a new version) |

```mermaid
flowchart TD
    R["GET /api/vN/tasks"] --> A["v1: array, unchanged"]
    R --> B["v2: page + filters<br/>PagedResult"]
    B --> F["filters + dates"]
    F --> C["count"]
    C --> S["whitelisted sort"]
    S --> P["page"]
```

### Postman checklist

| Request | Check |
|---|---|
| `?pageSize=500` | `pageSize: 100` |
| `?pageSize=0` | Doesn't return `totalPages: 2147483647` |
| `?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title` | Items match, `totalCount` = all matches |
| `?sortBy=unknown` | 200, default order |
| `?sortBy=Title&order=DESC` | Sorted by title, Z → A |
| `?isCompleted=maybe` | 400 ProblemDetails |
| Bonus: `?createdAfter=2026-01-01&createdBefore=2026-02-01&search=meeting&pageSize=5` | `totalCount` = matches in that range only |

---

## Troubleshooting

| Problem | Likely cause | Fix |
|---|---|---|
| `warning AV0013` / `AV0015` / `AV0016` | Deck config as-is | [notes §5.2](../dotnet-backend-session-11-12-notes.md#52-configure-it-in-programcs) |
| 404 on `/api/v1/users/1` | Route template missing `v{version:apiVersion}`, or no `[ApiVersion]` | Compare with notes §5.3 |
| 500 `AmbiguousMatchException: The request matched multiple endpoints` | Two controllers with the same route and the **same** `[ApiVersion]` | Give each controller a different version |
| No `api-supported-versions` header | `ReportApiVersions` not set | `options.ReportApiVersions = true` |
| Deprecated version missing from `api-supported-versions` | That's by design | It's in `api-deprecated-versions` |
| `CS0266 … IOrderedEnumerable … IQueryable` | `Func<…>` in the sort dictionary | `Expression<Func<TaskItem, object>>` |
| Filter ignored | Query name ≠ property name, or `bool` instead of `bool?` | Breakpoint in the action, check `filters` |
| `totalCount` equals the page size | `Count()` after `Take` | Count before paging |
| Sort only applies within a page | `OrderBy` after `Skip`/`Take` | Sort before paging |
