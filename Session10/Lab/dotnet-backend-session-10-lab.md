# Session 10 — Lab Notes: Error Handling for the Task API

> **Course:** Backend Development with .NET — Andalusia Academy
> **Goes with:** [Session 10 study notes](../dotnet-backend-session-10-notes.md) · **Source deck:** <https://seifmansour.com/courses/dotnet-backend/10>
> This file walks you through the **in-session lab** and the **take-home assignment**. It gives you the structure, skeletons with `// TODO`, the tests and hints, **but not the finished code**: that's your job.

> ℹ️ Everything here targets **.NET 10** (`net10.0`). Look at [`Session10.GlobalExceptionMiddleware`](../Demo/Session10.GlobalExceptionMiddleware/Middleware/GlobalExceptionMiddleware.cs) if you get stuck, but try on your own first.

---

## Contents

- [Before you start](#before-you-start)
- [Part 1 — In-session lab: Add error handling to the Task API](#part-1--in-session-lab-add-error-handling-to-the-task-api)
- [Part 2 — Take-home assignment: ProblemDetails everywhere](#part-2--take-home-assignment-problemdetails-everywhere)
- [Troubleshooting](#troubleshooting)

---

## Before you start

| You need | Check |
|---|---|
| .NET 10 SDK | `dotnet --version` prints `10.0.x` or newer |
| Your Task API from Session 08/09 (Controller → Service → Repository) | It runs and `GET /api/tasks` returns 200 |
| Postman, or a `.http` file | [Session 02 §5](../../Session02/dotnet-backend-session-02-notes.md#5-postman--api-testing) |

```bash
git switch -c feature/session-10-error-handling
```

The folders you'll add:

```text
YourTaskApi/
├── Exceptions/
│   └── DomainExceptions.cs           ← Part 1 step 1, Part 2
├── Middleware/
│   └── GlobalExceptionMiddleware.cs  ← Part 1 step 2
├── Controllers/TasksController.cs    ← Part 2: remove every try/catch
├── Services/TaskService.cs           ← Part 1 step 4, Part 2
└── Program.cs                        ← Part 1 step 3
```

---

## Part 1 — In-session lab: Add error handling to the Task API

**Time on the agenda:** 25 minutes.

### Step 1 — Exception classes

Create `Exceptions/DomainExceptions.cs` with **`NotFoundException`** and **`ValidationException`**, each with a constructor that takes a `message`.

```csharp
namespace YourTaskApi.Exceptions;

// TODO: public class NotFoundException : Exception { … }
// TODO: public class ValidationException : Exception { … }
// HINT: the constructor just passes the message on: ": base(message) { }"
```

> ⚠️ Don't add `using System.ComponentModel.DataAnnotations;` to a file that uses your `ValidationException`: you'll get **CS0104** (ambiguous reference). See [notes §6.1](../dotnet-backend-session-10-notes.md#61-the-domain-exception-hierarchy).

### Step 2 — The middleware

Create `Middleware/GlobalExceptionMiddleware.cs`:

```csharp
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using YourTaskApi.Exceptions;

namespace YourTaskApi.Middleware;

public class GlobalExceptionMiddleware
{
    // TODO: fields for RequestDelegate _next and ILogger<GlobalExceptionMiddleware> _logger
    // TODO: a constructor that receives both

    public async Task InvokeAsync(HttpContext context)
    {
        // TODO: try { await _next(context); }
        // TODO: catch (NotFoundException)   → 404, "Resource not found",  ex.Message
        // TODO: catch (ValidationException) → 422, "Validation failed",   ex.Message
        // TODO: catch (Exception)           → log it, 500, generic title and detail
        // HINT: specific catches first, catch (Exception) last
    }

    private static async Task WriteProblemDetails(HttpContext ctx, int status, string title, string detail)
    {
        // TODO: set the status code
        // TODO: build a ProblemDetails (Status, Title, Detail)
        // TODO: write it as JSON with Content-Type application/problem+json
        // HINT: WriteAsJsonAsync(problem) alone sends application/json — pass the content type as an argument
    }
}
```

| Requirement | Hint |
|---|---|
| Log the full exception for 500 | `_logger.LogError(ex, "Unhandled exception");` |
| Never send `ex.Message` for a 500 | Use a fixed `detail` like `"Please contact support with your traceId."` |
| `application/problem+json` | The third argument of `WriteAsJsonAsync` ([notes §5.3](../dotnet-backend-session-10-notes.md#53-writing-the-body)) |
| (Optional) `traceId` | `problem.Extensions["traceId"] = Activity.Current?.Id ?? ctx.TraceIdentifier;` |

### Step 3 — Register it first

In `Program.cs`, right after `var app = builder.Build();`:

```csharp
// TODO: app.UseMiddleware<…>();   ← before EVERY other app.Use… / app.Map… line
```

### Step 4 — Throw instead of returning `null`

```csharp
public TaskItem GetById(int id)          // HINT: the return type is no longer TaskItem?
{
    // TODO: find the task
    // TODO: if it's null → throw new NotFoundException($"Task with ID {id} was not found.");
    // TODO: return it
}
```

Then fix the controller: `GetById` becomes **one line**, `return Ok(_taskService.GetById(id));`. Update the interface (`ITaskService`) too.

### Step 5 & 6 — Test it

Add a temporary endpoint that throws, e.g. `[HttpGet("boom")]` that does `throw new Exception("Secret connection string here");`.

| # | Request | Expect | Check |
|---|---|---|---|
| 1 | `GET /api/tasks/1` | **200** + the task | Nothing changed for valid ids |
| 2 | `GET /api/tasks/999` | **404** | Body has `title`, `status`, `detail` |
| 3 | `GET /api/tasks/999` | — | Header `Content-Type: application/problem+json` |
| 4 | `GET /api/tasks/boom` | **500** | Body does **not** contain "Secret" or "at YourTaskApi…" |
| 5 | (look at the terminal) | a `fail:` line | The full exception **is** in the log |

```mermaid
flowchart LR
    T1["Test 1-3<br/>404 body + header"] --> T2["Test 4<br/>500 body is generic"]
    T2 --> T3["Test 5<br/>log has the details"]
    T3 --> D["✅ remove the<br/>boom endpoint"]
```

---

## Part 2 — Take-home assignment: ProblemDetails everywhere

### What to build

| Requirement | Where |
|---|---|
| `NotFoundException` → **404** in `GlobalExceptionMiddleware` | Done in Part 1 |
| `ConflictException` thrown from `TaskService.Create` if a task with the same title already exists → **409** | `Exceptions/`, `TaskService.Create`, a new `catch` |
| Middleware registered **first** in `Program.cs` | Done in Part 1 |
| **No** `try`/`catch` left in any controller | `Controllers/` |

### Acceptance criteria

- [ ] `GET /api/tasks/999` returns **404** with a valid ProblemDetails JSON body.
- [ ] `POST /api/tasks` with a duplicate title returns **409** with a ProblemDetails body.
- [ ] An unhandled `Exception` returns **500** with a generic message — no stack trace in the response.
- [ ] All error responses use `Content-Type: application/problem+json`.

**Bonus:** a `DueDateInPastException` thrown in `TaskService.Create` when the due date is in the past → **422 Unprocessable Entity** with a descriptive `detail`.

### Skeleton

```csharp
// Services/TaskService.cs
public TaskItem Create(TaskItem task)
{
    // TODO: if another task already has this title → throw new ConflictException(...)
    // HINT: compare titles ignoring case: string.Equals(a, b, StringComparison.OrdinalIgnoreCase)
    // HINT: trim the title before comparing, so "Buy milk " and "buy milk" count as the same

    // TODO (bonus): if task.DueDate is in the past → throw new DueDateInPastException(...)
    // HINT: compare with DateTime.UtcNow; your TaskItem needs a DueDate property first

    // … the existing create code …
}
```

| Requirement | Hint |
|---|---|
| Where to check for duplicates | The **service** (a business rule), not the controller or the repository |
| `ConflictException` → 409 | One more `catch` block **above** `catch (Exception)` |
| Remove `try`/`catch` from the controller | If an action still needs one, the service is missing an exception type |
| `BadRequest("Title is required.")` (plain text) from Session 08 | Use `[Required]` on the model instead → automatic 400 ProblemDetails ([notes §8.1](../dotnet-backend-session-10-notes.md#81-how-apicontroller-handles-validation)) |
| Bonus 422 | A new exception class + `catch` → `StatusCodes.Status422UnprocessableEntity` |

```mermaid
flowchart TD
    P["POST /api/tasks"] --> V{"[ApiController]<br/>model valid?"}
    V -->|"no"| R400["400<br/>automatic"]
    V -->|"yes"| S{"Service:<br/>title taken?"}
    S -->|"yes"| R409["ConflictException<br/>→ 409"]
    S -->|"no"| B{"bonus: due<br/>date past?"}
    B -->|"yes"| R422["DueDateInPast<br/>→ 422"]
    B -->|"no"| R201["201 Created"]
```

### Postman checklist

| Request | Expected status | Expected `Content-Type` |
|---|---|---|
| `GET /api/tasks/999` | 404 | `application/problem+json` |
| `POST /api/tasks` `{"title":"Buy milk"}` (first time) | 201 | `application/json; charset=utf-8` |
| `POST /api/tasks` `{"title":"buy milk"}` (again) | 409 | `application/problem+json` |
| `POST /api/tasks` `{}` | 400 | `application/problem+json; charset=utf-8` |
| An endpoint that throws `Exception` | 500 | `application/problem+json` |
| Bonus: `POST /api/tasks` with `"dueDate":"2020-01-01"` | 422 | `application/problem+json` |

A Postman post-response test for the header:

```javascript
pm.test("Is ProblemDetails", () => {
    pm.expect(pm.response.headers.get("Content-Type")).to.include("application/problem+json");
});
```

---

## Troubleshooting

| Problem | Likely cause | Fix |
|---|---|---|
| `Content-Type: application/json` on errors | `WriteAsJsonAsync(problem)` without the content type argument | [notes §5.3](../dotnet-backend-session-10-notes.md#53-writing-the-body) |
| 500 with a stack trace in the body | The middleware isn't registered, or registered **after** the code that throws | Move `app.UseMiddleware<…>()` to the top |
| Every error becomes 500 | `catch (Exception)` is **above** the specific catches, or you throw `Exception` instead of your types | Specific catches first; throw your own types |
| `CS0104: 'ValidationException' is an ambiguous reference` | `using System.ComponentModel.DataAnnotations;` in the same file | Remove that `using` or rename your class |
| `CS0246: … 'NotFoundException' could not be found` | Missing `using YourTaskApi.Exceptions;` | Add the `using` |
| 404 still has an empty body | The controller still does `return NotFound();` with an `if` | Let the service throw; the controller only calls `Ok(...)` |
| `System.InvalidOperationException: StatusCode cannot be set because the response has already started` | An exception after the response began streaming | Check `context.Response.HasStarted` and rethrow ([notes §5.2](../dotnet-backend-session-10-notes.md#52-the-middleware-class)) |
