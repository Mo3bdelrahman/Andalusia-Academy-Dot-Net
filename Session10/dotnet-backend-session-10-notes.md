# Session 10 — Error Handling & Clean Error Responses (Study Notes)

> **Course:** Backend Development with .NET — Andalusia Academy
> **Session:** 10 · Week 3 · 2 hours
> **Source deck:** <https://seifmansour.com/courses/dotnet-backend/10>
> Session 09 taught you **which status code** to return. This session decides **what the error body looks like**, and handles all errors in **one place** so controllers stay clean.

> ℹ️ **.NET 10 and C# 14.** Every sample and response here was run on ASP.NET Core 10. Fixes to the deck are marked ⚠️ **Correction**; newer extras are marked 🆕 (optional reading).

> Diagrams are written in **Mermaid**. They render on GitHub, Azure DevOps Wiki, Notion, and in VS Code with the *Markdown Preview Mermaid Support* extension.

---

## Table of Contents

1. [Session Goals & Agenda](#1-session-goals--agenda)
2. [Before You Start](#2-before-you-start)
3. [Why Error Handling Matters](#3-why-error-handling-matters)
4. [The ProblemDetails Standard](#4-the-problemdetails-standard)
5. [Global Exception Middleware](#5-global-exception-middleware)
6. [Custom Exception Types](#6-custom-exception-types)
7. [🆕 The Built-in Way: `IExceptionHandler`](#7--the-built-in-way-iexceptionhandler)
8. [Validation Errors](#8-validation-errors)
9. [Debugging Error Handling](#9-debugging-error-handling)
10. [Common Mistakes](#10-common-mistakes)
11. [Summary](#11-summary)
12. [Lab: Add Error Handling to the Task API](#12-lab-add-error-handling-to-the-task-api)
13. [Assignment: ProblemDetails Everywhere](#13-assignment-problemdetails-everywhere)
14. [Before Next Session](#14-before-next-session)
15. [Links](#15-links)

---

## 1. Session Goals & Agenda

By the end of the session you can:

- Write a **global exception middleware**.
- Return errors in the standard **ProblemDetails** shape.
- Tell **validation**, **business** and **unexpected** errors apart.
- **Throw** exceptions from the service layer and handle them in **one** place.
- **Never** send a stack trace to the client.

**The big idea:** code deep inside the app **throws**. **One** component at the front of the pipeline **catches** it and sends a clean response. Nothing in between needs `try`/`catch`.

```mermaid
flowchart LR
    S["Service<br/>throw NotFoundException"] -->|"bubbles up"| C["Controller<br/>no try/catch"]
    C -->|"bubbles up"| M["Exception handler<br/>first middleware"]
    M -->|"404 +<br/>ProblemDetails"| CL["Client"]
    M -.->|"full details"| L["Server log"]
```

| Time | Topic | Type | Duration |
|---|---|---|---|
| 0:00 | Why error handling matters | Discussion | 10 min |
| 0:10 | The ProblemDetails standard | Theory | 20 min |
| 0:30 | Global exception middleware | Demo | 25 min |
| 0:55 | Custom exception types | Theory + Demo | 20 min |
| 1:15 | Validation errors shape | Demo | 15 min |
| 1:30 | Lab — add error handling to the Task API | Lab | 25 min |
| 1:55 | Wrap-up | Discussion | 5 min |

---

## 2. Before You Start

Every demo is a **Web API** in [`Demo/Session10.Demo.slnx`](Demo/Session10.Demo.slnx). It runs until **Ctrl+C**; you send requests from the project's **`.http` file** or Postman (same setup as [Session 09 §2](../Session09/dotnet-backend-session-09-notes.md#2-before-you-start)).

| Project | Port | Sections |
|---|---|---|
| `Session10.ErrorResponses` | 5100 | §3 §4: bad vs good errors |
| `Session10.GlobalExceptionMiddleware` | 5101 | §5 §6: the middleware + domain exceptions |
| `Session10.ExceptionHandler` | 5102 | §7: 🆕 the built-in way |
| `Session10.ValidationErrors` | 5103 | §8: validation responses |
| `Session10.CommonMistakes` | 5104 | §10: `/api/wrong/…` next to `/api/right/…` |

- **Visual Studio 2026:** right-click a project → **Set as Startup Project** → **Ctrl+F5** → open its `.http` file → **Send request**.
- **VS Code / terminal:** in the `Demo` folder, `dotnet run --project Session10.GlobalExceptionMiddleware`, then **Send Request** in the `.http` file (REST Client extension).

**Two new habits this session:**

1. Read the **`Content-Type`** header of every error. It should be `application/problem+json`.
2. Keep the **API's terminal** visible. Unexpected errors are logged there with the full stack trace.

> ℹ️ **No Lab solution.** The lab and assignment are described step by step in [`Lab/dotnet-backend-session-10-lab.md`](Lab/dotnet-backend-session-10-lab.md).

---

## 3. Why Error Handling Matters

> ▶ **Run it:** `Session10.ErrorResponses` — send the requests in `Session10.ErrorResponses.http`.

### 3.1 Which API would you rather consume?

Four answers to "something went wrong":

| Request | Status | Body | Problem |
|---|---|---|---|
| ❌ `GET /api/errors/bad/generic` | 500 | `An error has occurred.` | Says nothing useful |
| ❌ `GET /api/errors/bad/leak` | 500 | `System.NullReferenceException … in E:\…\ErrorsController.cs:line 23` | Shows your code and file paths |
| ❌ `GET /api/errors/bad/ok-with-error` | **200** | `{"error":"Task 99 not found"}` | Looks like success |
| ✅ `GET /api/errors/good/tasks/99` | 404 | the ProblemDetails body below | — |

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Resource not found",
  "status": 404,
  "detail": "Task with ID 99 was not found.",
  "instance": "/api/errors/good/tasks/99",
  "traceId": "00-625edf9a459917994ab08f0325f2cfe5-fae99c4591e50452-00"
}
```

The good one has the right **status**, a **title** and **detail** a person can read, **no internals**, and a **traceId** to find the server log. The code is one call:

```csharp
[HttpGet("good/tasks/{id:int}")]
public IActionResult GoodNotFound(int id) =>
    Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Resource not found",
        detail: $"Task with ID {id} was not found.",
        instance: HttpContext.Request.Path);
```

> ⚠️ **Correction:** the deck's `type` link points to RFC **7231**. That RFC was replaced by **RFC 9110**, and .NET 10 writes the `rfc9110` link shown above.

### 3.2 Three categories of errors

| Code | Category | Example | Who must act? |
|---|---|---|---|
| **400** | **Validation**: the request data is wrong | Missing `title`, `priority: 9` when the max is 5 | The client fixes the request |
| **422** | **Business rule**: the data is fine, but a rule says no | Closing a task that's already closed | The user does something else |
| **500** | **Unexpected**: the server broke | Database down, a `null` reference | Nobody on the client. **Log it, never send the reason** |

```mermaid
flowchart TD
    Q1{"Is the request<br/>itself invalid?"} -->|"yes"| V["400<br/>validation error"]
    Q1 -->|"no"| Q2{"Does a business<br/>rule forbid it?"}
    Q2 -->|"yes"| B["422<br/>business error"]
    Q2 -->|"no"| Q3{"Did something<br/>fail on the server?"}
    Q3 -->|"yes"| U["500<br/>log it, generic message"]
    Q3 -->|"no"| OK["2xx<br/>success"]
```

**4xx** = the client must change something. **5xx** = the server broke; the client can only wait or retry. (404, 403, 409: [Session 09 §5.3](../Session09/dotnet-backend-session-09-notes.md#53-4xx--client-errors).)

### 3.3 Why a stack trace is dangerous

A stack trace shows an attacker your framework, file paths, class names and sometimes passwords inside the message. So split the information:

| Goes to the **client** | Goes to the **server log** |
|---|---|
| Status code, `title`, safe `detail`, `traceId` | Exception type, message, stack trace, `traceId` |

---

## 4. The ProblemDetails Standard

**ProblemDetails** is the standard JSON shape for HTTP errors. ASP.NET Core supports it out of the box, so you don't invent your own format.

> 🆕 The deck names **RFC 7807**. It was replaced by **RFC 9457** in 2023 with the same fields. Both names mean the same format.

### 4.1 The fields

| Field | Meaning | Example |
|---|---|---|
| `type` | A link that names the **kind** of error | `https://tools.ietf.org/html/rfc9110#section-15.5.5` |
| `title` | Short summary, **the same every time** | `Resource not found` |
| `status` | The status code again | `404` |
| `detail` | What went wrong **this time** (safe to show) | `Task with ID 99 was not found.` |
| `instance` | The URL of **this** request (optional) | `/api/errors/good/tasks/99` |
| `traceId` | An **extra** field ASP.NET Core adds; matches the log | `00-625edf9a…-00` |

The standard has five fields. Anything else (`traceId`, `errors`, your own `errorCode`) is an **extension**.

### 4.2 `Content-Type: application/problem+json`

Errors are sent as **`application/problem+json`**, not `application/json`, so the client knows it's an error **before** reading the body. `Problem()`, `NotFound()`, `ValidationProblem()` and the automatic 400 already do this. If you write the body yourself, see the ⚠️ in [§5.3](#53-writing-the-body).

### 4.3 Validation errors: `ValidationProblemDetails`

Validation errors add an **`errors`** object: field name → list of messages.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "DueDate": ["DueDate must be in the future."]
  },
  "traceId": "00-d874b48e623daa789ee410774454c5d4-74043e98f4789fe0-00"
}
```

`[ApiController]` sends this automatically when the request body is invalid ([§8](#8-validation-errors)).

### 4.4 Extra fields: extensions

Add your own field, such as an `errorCode` the frontend can translate, through `Extensions`:

```csharp
ProblemDetails problem = ProblemDetailsFactory.CreateProblemDetails(
    HttpContext,
    statusCode: StatusCodes.Status422UnprocessableEntity,
    title: "Business rule violated",
    detail: $"Task {id} is already closed.",
    instance: HttpContext.Request.Path);
problem.Extensions["errorCode"] = "TASK_ALREADY_CLOSED";
return UnprocessableEntity(problem);
```

```text
POST /api/errors/good/tasks/7/close   → 422
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"Business rule violated","status":422,
 "detail":"Task 7 is already closed.","instance":"/api/errors/good/tasks/7/close",
 "errorCode":"TASK_ALREADY_CLOSED","traceId":"00-…-00"}
```

> ⚠️ Build it with `ProblemDetailsFactory` or `Problem(...)`. A plain `new ProblemDetails { … }` comes back **without** `type` and `traceId`.

---

## 5. Global Exception Middleware

> ▶ **Run it:** `Session10.GlobalExceptionMiddleware` — send the requests in `Session10.GlobalExceptionMiddleware.http` from top to bottom.

### 5.1 Why one place?

Without it, **every** action needs its own `try`/`catch`, and they drift apart. Instead, **one middleware** at the front of the pipeline wraps everything after it in a `try` ([middleware: Session 08 §4](../Session08/dotnet-backend-session-08-notes.md#4-the-middleware-pipeline)). Any exception thrown later lands in its `catch`.

```mermaid
flowchart LR
    R["Request"] --> EH["GlobalException<br/>Middleware<br/>try { next }"]
    EH --> A["HttpsRedirection"]
    A --> B["Authorization"]
    B --> C["Controller"]
    C --> S["Service<br/>throws"]
    S -.->|"exception<br/>travels back"| EH
    EH -->|"ProblemDetails"| RESP["Response"]
```

### 5.2 The middleware class

```csharp
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);                       // run the rest of the pipeline
        }
        catch (Exception ex) when (context.Response.HasStarted)
        {
            _logger.LogError(ex, "Exception after the response started");
            throw;                                      // too late to send a ProblemDetails
        }
        catch (NotFoundException ex)
        {
            await WriteProblemDetails(context, 404, "Resource not found", ex.Message);
        }
        catch (ForbiddenException ex)
        {
            await WriteProblemDetails(context, 403, "Forbidden", ex.Message);
        }
        catch (ConflictException ex)
        {
            await WriteProblemDetails(context, 409, "Conflict", ex.Message);
        }
        catch (ValidationException ex)
        {
            await WriteProblemDetails(context, 422, "Validation failed", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", GetTraceId(context));
            await WriteProblemDetails(context, 500,
                "An unexpected error occurred.", "Please contact support with your traceId.");
        }
    }
}
```

- **`_next`** is "the rest of the pipeline". **`InvokeAsync`** runs once per request.
- **Specific `catch` blocks** = expected errors: a known status code, the message as `detail`.
- **`catch (Exception)` last** = unexpected errors: **log everything**, send a **generic** message.
- **Order matters:** C# uses the **first** matching `catch`, so `Exception` goes last ([Session 04 §6.3](../Session04/dotnet-backend-session-04-notes.md#63-catch-order-specific-first)).
- 🆕 The **`when (HasStarted)`** line is not in the deck: if part of the response was already sent, the status can't change any more, so it just logs and rethrows.

### 5.3 Writing the body

A middleware has no `return NotFound()`. It writes **straight to the response**: set the status code, then write the JSON.

```csharp
private static async Task WriteProblemDetails(HttpContext ctx, int status, string title, string detail)
{
    ctx.Response.StatusCode = status;

    var problem = new ProblemDetails
    {
        Type = TypeFor(status),                  // e.g. https://tools.ietf.org/html/rfc9110#section-15.5.5
        Title = title,
        Status = status,
        Detail = detail,
        Instance = ctx.Request.Path,
    };
    problem.Extensions["traceId"] = GetTraceId(ctx);

    await ctx.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, "application/problem+json");
}

// The same id ASP.NET Core puts in its own ProblemDetails bodies.
private static string GetTraceId(HttpContext ctx) => Activity.Current?.Id ?? ctx.TraceIdentifier;
```

> ⚠️ **Correction: two problems with the deck's helper.**
> 1. It sets `ContentType = "application/problem+json"` and then calls `WriteAsJsonAsync(problem)`. That call **overwrites** the header, so the client gets **`application/json; charset=utf-8`**. Pass the content type **into** `WriteAsJsonAsync`, as above.
> 2. It only sets `status`, `title` and `detail`. The version above adds `type`, `instance` and `traceId`.

What the demo sends (all with `Content-Type: application/problem+json`):

| Request | Status | `detail` |
|---|---|---|
| `GET /api/tasks/999` | 404 | `Task with ID 999 was not found.` |
| `POST /api/tasks/2/complete` (second time) | 422 | `Task 2 is already completed.` |
| `PUT /api/tasks/3/title` `{"title":"read the course rules"}` | 409 | `Another task is already called 'read the course rules'.` |
| `DELETE /api/tasks/1` | 403 | `Task 1 is pinned and can't be deleted.` |
| `GET /api/tasks/crash` | 500 | `Please contact support with your traceId.` |

### 5.4 The traceId: from the client's screen to your log

The 500 response and the log line carry **the same `traceId`**:

```text
Client gets:
{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An unexpected error occurred.","status":500,
 "detail":"Please contact support with your traceId.","instance":"/api/tasks/crash",
 "traceId":"00-09a456b3e7cf42d6c6d8b14402facaf4-f07226286961fbb2-00"}

Server console shows:
fail: Session10.GlobalExceptionMiddleware.Middleware.GlobalExceptionMiddleware[0]
      Unhandled exception. TraceId: 00-09a456b3e7cf42d6c6d8b14402facaf4-f07226286961fbb2-00
      System.InvalidOperationException: Login failed for user 'sa' on Server=prod-db-01;Password=Secr3t!
```

```mermaid
flowchart LR
    U["User reports<br/>the traceId"] --> DEV["Developer searches<br/>the logs"]
    DEV --> LOG["Log entry<br/>full stack trace"]
    LOG --> FIX["Bug found<br/>and fixed"]
```

**The password never left the server.** That's the whole point.

### 5.5 Registration order

Middleware runs **in the order you register it**. The exception handler must be **first**, so everything after it is inside its `try`.

```csharp
var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();   // FIRST

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

```mermaid
flowchart LR
    subgraph WRONG["❌ Registered late"]
        direction TB
        W1["Middleware X<br/>throws"] --> W2["Exception handler"]
        W2 --> W3["Controllers"]
        W1 -.->|"escapes"| W4["raw 500<br/>stack trace in Dev"]
    end
    subgraph RIGHT["✅ Registered first"]
        direction TB
        R1["Exception handler"] --> R2["Middleware X<br/>throws"]
        R2 --> R3["Controllers"]
        R2 -.->|"caught"| R1
    end
    WRONG ~~~ RIGHT
```

`Session10.CommonMistakes` shows both: a middleware that throws **before** the handler gives `500 text/plain` with a stack trace (in Development); the same middleware **after** it gives a clean ProblemDetails.

---

## 6. Custom Exception Types

> ▶ **Run it:** the same project as §5, `Session10.GlobalExceptionMiddleware`.

The middleware picks the status code from the exception **type**. So give each kind of error its own class. (Custom exceptions in plain C#: [Session 04 §6.6](../Session04/dotnet-backend-session-04-notes.md#66-custom-exception-types).)

### 6.1 The domain exception hierarchy

```csharp
// Exceptions/DomainExceptions.cs
public class NotFoundException : Exception            // → 404
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : Exception            // → 409
{
    public ConflictException(string message) : base(message) { }
}

public class ForbiddenException : Exception           // → 403
{
    public ForbiddenException(string message) : base(message) { }
}

public class ValidationException : Exception          // → 422 (a broken business rule)
{
    public ValidationException(string message) : base(message) { }
}
```

```mermaid
flowchart TD
    E["Exception"] --> NF["NotFoundException<br/>404"]
    E --> CO["ConflictException<br/>409"]
    E --> FO["ForbiddenException<br/>403"]
    E --> VA["ValidationException<br/>422"]
    E --> OT["anything else<br/>500"]
```

> ⚠️ **Watch out for `ValidationException`:**
> - The deck's slide 14 forgets this class, but the middleware catches it, so slide 14 alone gives **`error CS0246`** (type not found). Create it, as the lab does.
> - Here it means **"a business rule failed" (422)**. Bad **input** (400) is handled by `[ApiController]` before your code runs ([§8](#8-validation-errors)).
> - .NET also has `System.ComponentModel.DataAnnotations.ValidationException`. With both namespaces in one file you get **`error CS0104`** (ambiguous). Remove that `using`, or name yours `BusinessRuleException`.

### 6.2 Throw from the service layer

The service **decides** what's wrong and throws. It knows nothing about HTTP:

```csharp
public TaskItem GetById(int id)
{
    var task = _repository.GetById(id);
    if (task is null)
        throw new NotFoundException($"Task with ID {id} was not found.");   // → 404
    return task;
}

public TaskItem Complete(int id)
{
    var task = GetById(id);                                                  // may throw 404
    if (task.IsCompleted)
        throw new ValidationException($"Task {id} is already completed.");   // → 422
    task.IsCompleted = true;
    return task;
}
```

`GetById` now returns `TaskItem`, never `null`: if it returns, the task exists.

### 6.3 A clean controller

```csharp
[HttpGet("{id:int}")]
public IActionResult GetById(int id) => Ok(_taskService.GetById(id));

[HttpPost("{id:int}/complete")]
public IActionResult Complete(int id) => Ok(_taskService.Complete(id));
```

**No `try`/`catch`. No `if (task is null) return NotFound();`.** If the service throws, the middleware answers.

```mermaid
flowchart LR
    REQ["GET /api/tasks/999"] --> MW["Middleware<br/>try"]
    MW --> CT["Controller<br/>Ok(service.GetById)"]
    CT --> SV["Service<br/>task is null"]
    SV -->|"throw<br/>NotFoundException"| MW
    MW -->|"catch → 404"| RES["ProblemDetails<br/>response"]
```

### 6.4 Design principle

> **"Throw from the service layer. Handle in middleware. The controller should never see a try-catch block."**

| Layer | Its job with errors |
|---|---|
| **Service** | Decide something is wrong → `throw new XxxException("…")` |
| **Controller** | Nothing |
| **Middleware** | Exception type → status code, write ProblemDetails, log unexpected ones |

---

## 7. 🆕 The Built-in Way: `IExceptionHandler`

> ▶ **Run it:** `Session10.ExceptionHandler` — send the requests in `Session10.ExceptionHandler.http`.

**Optional, not needed for the lab.** Since .NET 8, ASP.NET Core has this middleware **built in**. Use the hand-written one to **learn**; use this one in **real projects**.

**1. Register** (in `Program.cs`):

```csharp
builder.Services.AddProblemDetails();                       // writes type, traceId, problem+json for you
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

var app = builder.Build();
app.UseExceptionHandler();                                  // FIRST, like before
app.UseStatusCodePages();                                   // also gives empty 404s a ProblemDetails body
```

**2. One base class** that knows its own status code:

```csharp
public abstract class DomainException(string message, int statusCode, string title) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}

public class NotFoundException(string message)
    : DomainException(message, StatusCodes.Status404NotFound, "Resource not found");
```

**3. One handler.** Return `true` = "I handled it"; `false` = "not mine".

```csharp
public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
{
    int status = exception is DomainException d ? d.StatusCode : StatusCodes.Status500InternalServerError;
    if (status == 500)
        _logger.LogError(exception, "Unhandled exception");     // .NET 10 won't log it for you

    httpContext.Response.StatusCode = status;
    return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
    {
        HttpContext = httpContext,
        Exception = exception,
        ProblemDetails = exception is DomainException domain
            ? new ProblemDetails { Status = status, Title = domain.Title, Detail = domain.Message }
            : new ProblemDetails { Title = "An unexpected error occurred.",
                                   Detail = "Please contact support with your traceId." },
    });
}
```

**A new error = a new class.** The handler never changes.

> ⚠️ **.NET 10 change:** when a handler returns `true`, ASP.NET Core **no longer logs** the exception (it did in .NET 8 and 9). We tested it: no `fail:` line at all. **Log 500s yourself.**

| | Hand-written middleware | `IExceptionHandler` |
|---|---|---|
| `type`, `traceId`, `problem+json` | You add them | Automatic |
| Logging | You log | You log (.NET 10) |
| Use it for | **This course's lab** | Real projects |

---

## 8. Validation Errors

> ▶ **Run it:** `Session10.ValidationErrors` — send the requests in `Session10.ValidationErrors.http`.

### 8.1 How `[ApiController]` handles validation

With `[ApiController]`, the model is checked **before your action runs**. If a rule fails, your action is **never called** and the client gets a 400.

```csharp
public class CreateTaskRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string? Title { get; set; }

    [Range(1, 5)]
    public int Priority { get; set; } = 3;

    public DateTime? DueDate { get; set; }
}
```

```mermaid
flowchart LR
    R["POST body"] --> MB["Model binding<br/>JSON → object"]
    MB --> VAL["Validation<br/>[Required], [Range]…"]
    VAL -->|"valid"| ACT["Your action<br/>runs"]
    VAL -->|"invalid"| R400["400<br/>ValidationProblemDetails"]
```

`POST /api/tasks` with `{"title":"Go","priority":9}` → **400**:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "instance": "/api/tasks",
  "errors": {
    "Title": ["The field Title must be a string with a minimum length of 3 and a maximum length of 100."],
    "Priority": ["The field Priority must be between 1 and 5."]
  },
  "traceId": "00-e5245e1e83fe6fefccd079f0d7ea0534-6e83080bc6e5c9d7-00",
  "errorCode": "VALIDATION_FAILED"
}
```

(`instance` and `errorCode` are added in [§8.3](#83--add-fields-to-every-problemdetails-customizeproblemdetails); the rest is the default.) Broken JSON such as `"priority":"high"` is reported the same way, under the key `$.priority`.

### 8.2 The deck's custom response factory

The deck replaces the response with `InvalidModelStateResponseFactory`:

```csharp
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    k => k.Key,
                    v => v.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
            var problem = new ValidationProblemDetails(errors)
            {
                Status = 400,
                Title = "One or more validation errors occurred."
            };
            return new BadRequestObjectResult(problem);
        };
    });
```

> ⚠️ **Correction:** this makes the response **worse**: built by hand, it **loses `type` and `traceId`** (try `/api/deck-style/tasks` in the demo). The **default, with no factory**, already gives the deck's shape plus those fields. **Keep the default**; to add fields, use §8.3.

### 8.3 🆕 Add fields to every ProblemDetails: `CustomizeProblemDetails`

To add **one more field** to **every** error, do it once:

```csharp
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Instance ??= ctx.HttpContext.Request.Path;
        if (ctx.ProblemDetails is HttpValidationProblemDetails)
        {
            ctx.ProblemDetails.Extensions["errorCode"] = "VALIDATION_FAILED";
        }
    };
});
```

It runs for the automatic 400, `ValidationProblem()`, `Problem()`, `NotFound()` and the §7 handler.

### 8.4 A rule only code can check

"The due date must be in the future" depends on **today**, so it needs code. Add the error to `ModelState` and return `ValidationProblem`; the client gets the same 400 shape:

```csharp
if (request.DueDate is not null && request.DueDate.Value.Date <= DateTime.UtcNow.Date)
{
    ModelState.AddModelError(nameof(request.DueDate), "DueDate must be in the future.");
    return ValidationProblem(ModelState);
}
```

| Where the rule lives | Runs when | Response |
|---|---|---|
| Attribute (`[Required]`, `[Range]`) | Before the action | Automatic 400 |
| Code in the action + `ValidationProblem(ModelState)` | Inside the action | 400, same shape |
| Business rule in the service → `throw` | Inside the service | 422 via the exception handler |

---

## 9. Debugging Error Handling

| Symptom | What to check |
|---|---|
| A 500 you didn't expect | The API's console: the `fail:` line and stack trace |
| Find the log for a client's error | Search the log for the response's `traceId` |
| Stop where the exception is thrown | VS: **Exception Settings** (`Ctrl+Alt+E`) → **Common Language Runtime Exceptions**. VS Code: **Breakpoints** → **All Exceptions** |
| `Content-Type` is `application/json` | The last argument of `WriteAsJsonAsync` ([§5.3](#53-writing-the-body)) |
| Exception escapes your handler | Order of the `app.Use…` lines in `Program.cs` |
| No `type`/`traceId` in the body | Use `Problem()` / `ProblemDetailsFactory`, not `new ProblemDetails { … }` |

> **Try it:** in `Session10.GlobalExceptionMiddleware`, put a breakpoint on `throw new NotFoundException(...)` in `TaskService.GetById` and one on `catch (NotFoundException ex)` in the middleware. Send `GET /api/tasks/999`, press **F5**, and watch execution **jump straight from the service to the middleware**: the controller's `return Ok(...)` never runs.

---

## 10. Common Mistakes

> ▶ **Run it:** `Session10.CommonMistakes` (port 5104) and its `.http` file. Every ❌ request has a ✅ twin.

| # | Mistake | What goes wrong | Do this instead |
|---|---|---|---|
| 1 | `try`/`catch` in every action | Repeated, inconsistent error code | One exception handler |
| 2 | `throw new Exception("not found")` | Looks like a crash → **500** | `throw new NotFoundException(...)` → **404** |
| 3 | `StatusCode(500, ex.Message)` | Sends `…Password=Secr3t!` to the client | Log `ex`; send a generic `detail` + `traceId` |
| 4 | `catch { return Ok(empty list); }` | Database down, client sees **200 `[]`** | Don't catch what you can't handle |
| 5 | `ex.Message.Contains("not found")` | Message says "does not exist" → **500** | Match on the exception **type** |
| 6 | Handler registered after other middleware | Their exceptions escape: **500 + stack trace** | Register the handler **first** |
| 7 | `ContentType = …` then `WriteAsJsonAsync(problem)` | Header becomes `application/json` | Pass `"application/problem+json"` to `WriteAsJsonAsync` |
| 8 | `new ProblemDetails { … }` / a hand-built validation factory | No `type`, no `traceId` | `Problem(...)`, `ProblemDetailsFactory`, or the default |

```mermaid
flowchart TD
    Q{"Can I do something<br/>useful about it here?"} -->|"yes: retry,<br/>fallback"| C["catch it here"]
    Q -->|"no"| T{"Is it an<br/>expected outcome?"}
    T -->|"yes: not found,<br/>conflict, rule"| D["throw a<br/>domain exception"]
    T -->|"no: a bug,<br/>a crash"| L["let it fly<br/>handler logs + 500"]
```

---

## 11. Summary

- **Never send stack traces or exception messages** to clients. Log them on the server.
- **Three categories:** validation **400**, business rule **422**, unexpected **500**.
- **ProblemDetails** is the standard error shape (`type`, `title`, `status`, `detail`, `instance` + `traceId`), sent as **`application/problem+json`**.
- **One exception handler, registered first**, keeps controllers free of `try`/`catch`.
- **Throw from the service, handle in middleware.** The exception **type** decides the status code.
- The **`traceId`** links the client's error to the full log entry.
- `[ApiController]` sends a good **400** automatically; keep the default.
- 🆕 For real projects: **`AddProblemDetails` + `IExceptionHandler`**, and log 500s yourself.

---

## 12. Lab: Add Error Handling to the Task API

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-10-lab.md`](Lab/dotnet-backend-session-10-lab.md#part-1--in-session-lab-add-error-handling-to-the-task-api) — steps, skeletons, a Postman test table and hints. No solution project.

Starting from the Session 08 Task API (25 minutes):

1. Create `NotFoundException` and `ValidationException` in an `Exceptions/` folder.
2. Write `GlobalExceptionMiddleware` with a `catch` for each, plus a catch-all.
3. Register it in `Program.cs` **before** all other middleware.
4. Make `TaskService.GetById` **throw** `NotFoundException` instead of returning `null`.
5. In Postman: `GET /api/tasks/999` returns a clean **404** ProblemDetails.
6. Throw an unhandled `Exception` on purpose and check there's **no stack trace** in the response.

```mermaid
flowchart LR
    E["Exceptions/<br/>two classes"] --> M["Middleware/<br/>GlobalExceptionMiddleware"]
    M --> P["Program.cs<br/>register first"]
    P --> S["TaskService<br/>throw, not null"]
    S --> T["Postman<br/>404 + 500 checks"]
```

---

## 13. Assignment: ProblemDetails Everywhere

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-10-lab.md`](Lab/dotnet-backend-session-10-lab.md#part-2--take-home-assignment-problemdetails-everywhere) — design table, skeletons, hints and a Postman checklist. No solution code.

**What to build:**

- [ ] `NotFoundException` → **404** in `GlobalExceptionMiddleware`.
- [ ] `ConflictException`, thrown by `TaskService.Create` for a duplicate title → **409**.
- [ ] The middleware registered **first** in `Program.cs`.
- [ ] No `try`/`catch` left in the controller.

**Acceptance criteria:**

- [ ] `GET /api/tasks/999` → **404** with a ProblemDetails body.
- [ ] `POST /api/tasks` with a duplicate title → **409** with a ProblemDetails body.
- [ ] An unhandled `Exception` → **500**, generic message, **no stack trace**.
- [ ] Every error has **`Content-Type: application/problem+json`** (see [§5.3](#53-writing-the-body)).

**Bonus:** a `DueDateInPastException` thrown by `TaskService.Create` → **422** with a clear `detail`.

```mermaid
flowchart TD
    R["Request"] --> MW["GlobalExceptionMiddleware<br/>first"]
    MW --> C["TasksController<br/>no try/catch"]
    C --> S["TaskService"]
    S -->|"id missing"| NF["NotFoundException<br/>→ 404"]
    S -->|"same title"| CF["ConflictException<br/>→ 409"]
    S -->|"due date past"| DD["DueDateInPast<br/>→ 422 bonus"]
    S -->|"bug"| EX["Exception<br/>→ 500 generic"]
```

---

## 14. Before Next Session

**Next: [Sessions 11 & 12, API Versioning · Pagination, Filtering & Sorting](../Session11-12/dotnet-backend-session-11-12-notes.md)**

Session 11 shows how to **change** your API without breaking existing clients (API versions with the **Asp.Versioning** package), including what to answer when a client calls an old version.

**To do:**

- [ ] Finish the lab ([§12](#12-lab-add-error-handling-to-the-task-api)) and the assignment ([§13](#13-assignment-problemdetails-everywhere)), and push them.
- [ ] Add a Postman test per error ([Session 09 §7](../Session09/dotnet-backend-session-09-notes.md#7-testing-status-codes-in-postman)) that checks the status **and** the `Content-Type`.
- [ ] Think: you rename a JSON field in a response. Which clients break?

**Think about:**

1. A client sends `{"title": ""}`. Who answers, and with which code?
2. Why must the exception middleware be registered first?
3. The database is down. What does the client see, and what do you see?
4. You set `ContentType = "application/problem+json"`, then call `WriteAsJsonAsync(problem)`. What `Content-Type` does the client get?
5. Why throw `NotFoundException` instead of returning `null`?
6. A user reports "I got an error". What do you ask them for?

<details>
<summary>Answers</summary>

1. `[ApiController]`, **before** your action runs: **400** ValidationProblemDetails (§8.1).
2. It only catches exceptions from what runs **after** it (§5.5).
3. Client: **500** with a generic message and a `traceId`. You: the full stack trace in the log, same `traceId` (§5.4).
4. `application/json; charset=utf-8`: the call overwrites it (§5.3).
5. The **type** carries the meaning to the handler, and the controller stays one line (§6.2).
6. The **`traceId`** from the response (§5.4).

</details>

---

## 15. Links

| Topic | Link |
|---|---|
| Handle errors in ASP.NET Core web APIs | <https://learn.microsoft.com/aspnet/core/web-api/handle-errors> |
| Handle errors in ASP.NET Core (`UseExceptionHandler`, `IExceptionHandler`) | <https://learn.microsoft.com/aspnet/core/fundamentals/error-handling> |
| .NET 10: exception handler diagnostics suppressed | <https://learn.microsoft.com/dotnet/core/compatibility/aspnet-core/10/exception-handler-diagnostics-suppressed> |
| RFC 9457: Problem Details for HTTP APIs | <https://www.rfc-editor.org/rfc/rfc9457> |
| Write custom ASP.NET Core middleware | <https://learn.microsoft.com/aspnet/core/fundamentals/middleware/write> |
| Middleware order | <https://learn.microsoft.com/aspnet/core/fundamentals/middleware/#middleware-order> |
| Model validation | <https://learn.microsoft.com/aspnet/core/mvc/models/validation> |
| Best practices for exceptions | <https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions> |
| Manage exceptions with the debugger (VS) | <https://learn.microsoft.com/visualstudio/debugger/managing-exceptions-with-the-debugger> |
