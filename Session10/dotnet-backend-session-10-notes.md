# Session 10 — Error Handling & Clean Error Responses (Study Notes)

> **Course:** Backend Development with .NET — Andalusia Academy
> **Session:** 10 · Week 3 · 2 hours
> **Source deck:** <https://seifmansour.com/courses/dotnet-backend/10>
> Session 09 taught you **which status code** to return. This session decides **what the error body looks like**, and puts all error handling in **one place** so controllers stay clean. Every later session (versioning, pagination, auth, EF Core) returns its errors through what you build today.

> ℹ️ **These notes use .NET 10 and C# 14.** Everything in the deck works on .NET 10, except where marked ⚠️ **Correction**. Newer things worth knowing are marked 🆕. Every code sample and every HTTP response here was run on ASP.NET Core 10 (runtime 10.0.16, built with SDK 11.0.100 targeting `net10.0`). Extra detail beyond the deck comes from RFC 9457, RFC 9110 and Microsoft Learn (see [Links](#15-links)).

> Diagrams are written in **Mermaid**. They render on GitHub, Azure DevOps Wiki, Notion, and in VS Code with the *Markdown Preview Mermaid Support* extension.

---

## Table of Contents

1. [Session Goals & Agenda](#1-session-goals--agenda)
2. [Before You Start](#2-before-you-start) · [Practice projects](#23-practice-projects-for-this-session)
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

By the end of the session you should be able to:

- **Implement a global exception handling middleware** in .NET.
- **Return structured error responses** following the ProblemDetails standard (RFC 7807, now RFC 9457).
- **Distinguish** between validation errors, business errors and unexpected errors.
- **Throw domain exceptions from the service layer** and handle them in one place.
- **Never expose internal stack traces** to API consumers.

**The big idea:** code deep inside your app **throws**; **one** component at the front of the pipeline **catches** and turns the exception into a clean, standard response. Nothing in between needs a `try`/`catch`.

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
| 0:10 | The ProblemDetails standard (RFC 7807) | Theory | 20 min |
| 0:30 | Global exception middleware | Demo | 25 min |
| 0:55 | Custom exception types | Theory + Demo | 20 min |
| 1:15 | Validation errors shape | Demo | 15 min |
| 1:30 | Lab — add error handling to the Task API | Lab | 25 min |
| 1:55 | Wrap-up | Discussion | 5 min |

---

## 2. Before You Start

### 2.1 Running the demos

The same setup as [Session 09 §2](../Session09/dotnet-backend-session-09-notes.md#2-before-you-start): every demo is a **Web API** that keeps running until **Ctrl+C**. You send requests from the project's **`.http` file** or **Postman**.

| Way | How |
|---|---|
| Visual Studio 2026 | Set as startup project → **http** profile → **Ctrl+F5** → open the `.http` file → **Send request** |
| VS Code / terminal | `dotnet run --project Session10.GlobalExceptionMiddleware`, then **Send Request** in the `.http` file (REST Client extension) |
| curl | `curl -i http://localhost:5101/api/tasks/999` (`-i` shows the status line and headers) |

### 2.2 New this session: read the headers and the log

Two things matter more than before:

1. **The `Content-Type` header** of every error. A correct error says `application/problem+json`, not `application/json`. In Postman: the **Headers** tab of the response. With curl: `-i`.
2. **The terminal where the API runs.** Unexpected errors are **logged there** with the full stack trace, while the client only gets a short message. Keep that window visible.

```text
HTTP/1.1 404 Not Found
Content-Type: application/problem+json                 ← the error media type

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Resource not found",
 "status":404,"detail":"Task with ID 999 was not found.","instance":"/api/tasks/999",
 "traceId":"00-f7fcb4ab7a29a9b294bf4bc46b23abcf-312bfd1990f81787-00"}
```

### 2.3 Practice projects for this session

Ready-made code is in this `Session10` folder, next to these notes (see [README.md](README.md)):

```text
Session10/
├── Demo/Session10.Demo.slnx                    ← one project per topic
│   ├── Session10.ErrorResponses                §3 §4   Web API (port 5100): bad vs good errors, the ProblemDetails fields
│   ├── Session10.GlobalExceptionMiddleware     §5 §6   Web API (port 5101): the deck's middleware (fixed) + domain exceptions
│   ├── Session10.ExceptionHandler              §7      Web API (port 5102): 🆕 AddProblemDetails + IExceptionHandler
│   ├── Session10.ValidationErrors              §8      Web API (port 5103): automatic 400, custom factory, CustomizeProblemDetails
│   └── Session10.CommonMistakes                §10     Web API (port 5104): /api/wrong/… next to /api/right/…
└── Lab/dotnet-backend-session-10-lab.md        ← lab + assignment walkthrough (no solution code)
```

| | Visual Studio 2026 | VS Code |
|---|---|---|
| Open | **File → Open → Project/Solution** → `Demo\Session10.Demo.slnx` | `code Session10` |
| Pick a demo | Right-click the project → **Set as Startup Project** | In the `Demo` folder: `dotnet run --project Session10.GlobalExceptionMiddleware` |
| Run | `Ctrl+F5` | the command above, or `F5` → **C#** to debug |
| Send requests | The project's `.http` file → **Send request** | Same, with the REST Client extension |

> ℹ️ **No Lab solution this time.** The lab and the assignment are described step by step in [`Lab/dotnet-backend-session-10-lab.md`](Lab/dotnet-backend-session-10-lab.md).

---

## 3. Why Error Handling Matters

> ▶ **Run it:** `Session10.ErrorResponses` in [`Demo`](Demo/Session10.ErrorResponses/Controllers/ErrorsController.cs) — `dotnet run --project Session10.ErrorResponses`, then send the requests in `Session10.ErrorResponses.http`.

An API that crashes silently, sends stack traces, or returns 200 with an error in the body is **a liability, not an API**. Every caller deserves a **clear, consistent, safe** signal when something goes wrong.

### 3.1 Which API would you rather consume?

What the demo returns for the same kind of problem:

| Request | Status | Content-Type | Body |
|---|---|---|---|
| ❌ `GET /api/errors/bad/generic` | 500 | `text/plain` | `An error has occurred.` |
| ❌ `GET /api/errors/bad/leak` | 500 | `text/plain` | `System.NullReferenceException: Object reference not set to an instance of an object. at …ErrorsController.BadLeak() in E:\…\ErrorsController.cs:line 23` |
| ❌ `GET /api/errors/bad/ok-with-error` | **200** | `application/json` | `{"error":"Task 99 not found"}` |
| ✅ `GET /api/errors/good/tasks/99` | 404 | `application/problem+json` | the ProblemDetails body below |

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

```mermaid
flowchart LR
    subgraph BAD["❌ The wrong way"]
        direction TB
        B1["#quot;An error has occurred.#quot;<br/>too generic to act on"]
        B2["Stack trace, file names<br/>a map for attackers"]
        B3["200 + error body<br/>looks like success"]
        B1 ~~~ B2 ~~~ B3
    end
    subgraph GOOD["✅ The right way"]
        direction TB
        G1["Right status code<br/>404"]
        G2["Machine-readable<br/>type + status"]
        G3["Human-readable<br/>title + detail"]
        G4["traceId<br/>to find the log"]
        G1 ~~~ G2 ~~~ G3 ~~~ G4
    end
    BAD ~~~ GOOD
```

**What the good one gives you:** a machine-readable `type`, a human-readable `detail`, **no internals**, and a `traceId` to find the matching log entry on the server.

The demo code for the good one is one line:

```csharp
[HttpGet("good/tasks/{id:int}")]
public IActionResult GoodNotFound(int id) =>
    Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Resource not found",
        detail: $"Task with ID {id} was not found.",
        instance: HttpContext.Request.Path);
```

> ⚠️ **Correction:** the deck's example `type` is `https://tools.ietf.org/html/rfc7231#section-6.5.4`. RFC 7231 was replaced by **RFC 9110** in 2022, and **.NET 10 writes `https://tools.ietf.org/html/rfc9110#section-15.5.5`** for a 404 (we checked). Both point to the definition of "404 Not Found".

### 3.2 Three categories of errors

**Not all errors are equal.** Telling them apart lets you return the right code and a message the client can act on.

| Code | Category | Example | Who must act? |
|---|---|---|---|
| **400** | **Validation error**: the request data is invalid | Missing `title`, wrong date format, `priority: 9` when the max is 5 | The client: fix the request, then retry |
| **422** | **Business error**: the data is valid, but a domain rule says no | Closing a task that's already closed, booking a sold-out slot | The user: do something different |
| **500** | **Unexpected error**: something broke on the server | Database connection dropped, a `null` reference | Nobody on the client side. **Log it. Never send the reason.** |

```mermaid
flowchart TD
    Q1{"Is the request<br/>itself invalid?"} -->|"yes"| V["400<br/>validation error"]
    Q1 -->|"no"| Q2{"Does a business<br/>rule forbid it?"}
    Q2 -->|"yes"| B["422<br/>business error"]
    Q2 -->|"no"| Q3{"Did something<br/>fail on the server?"}
    Q3 -->|"yes"| U["500<br/>log it, generic message"]
    Q3 -->|"no"| OK["2xx<br/>success"]
```

**Rule of thumb:** **4xx** means the client did something wrong and **must act**. **5xx** means something broke on the server and the client can only **wait or retry**. (More 4xx codes, like 404, 409 and 403, are in [Session 09 §5.3](../Session09/dotnet-backend-session-09-notes.md#53-4xx--client-errors).)

### 3.3 Why a stack trace is dangerous

A stack trace tells an attacker your **framework, file paths, class names, line numbers**, and sometimes **connection strings** in the exception message. The demo's `bad/leak` endpoint shows a real file path from this machine. **Log the details on the server; send the client a short message and a `traceId`.**

| Goes to the **client** | Goes to the **server log** |
|---|---|
| Status code, `title`, safe `detail`, `traceId` | Exception type, message, stack trace, `traceId` |

---

## 4. The ProblemDetails Standard

> ▶ **Run it:** `Session10.ErrorResponses` in [`Demo`](Demo/Session10.ErrorResponses/Controllers/ErrorsController.cs) — `dotnet run --project Session10.ErrorResponses`.

**ProblemDetails** is a standard JSON shape for HTTP error responses. You don't invent your own format: **ASP.NET Core supports it out of the box**, and frontend developers already know how to read it.

> 🆕 The deck names **RFC 7807**. In 2023 it was replaced by **RFC 9457** ("Problem Details for HTTP APIs"): same JSON fields, same `application/problem+json`, a few clarifications and a registry of common `type` values. People still say "RFC 7807"; both mean the same format.

### 4.1 The fields

| Field | Meaning | In the example |
|---|---|---|
| `type` | A URI that identifies the **kind** of error. Links to the spec or your own error catalogue. | `https://tools.ietf.org/html/rfc9110#section-15.5.5` |
| `title` | A short summary. **The same every time** this kind of error happens. | `Resource not found` |
| `status` | The HTTP status code, repeated in the body. | `404` |
| `detail` | What went wrong **this time**. Safe to show to a user. | `Task with ID 99 was not found.` |
| `instance` | The URI of **this** request (optional). Handy in support tickets. | `/api/errors/good/tasks/99` |
| `traceId` | Not in the RFC: an **extension** ASP.NET Core adds. Find the matching log line with it. | `00-625edf9a…-fae99c45…-00` |

```mermaid
flowchart LR
    P["ProblemDetails"] --> T["type<br/>which kind"]
    P --> TI["title<br/>short, fixed"]
    P --> S["status<br/>the code"]
    P --> D["detail<br/>this time"]
    P --> I["instance<br/>this request"]
    P --> X["extensions<br/>traceId, errors…"]
```

> ℹ️ The deck lists **six** fields including `traceId`. The standard has **five** (`type`, `title`, `status`, `detail`, `instance`); anything else, like `traceId` or `errors`, is an **extension member**. ASP.NET Core adds `traceId` for you.

### 4.2 `Content-Type: application/problem+json`

Error responses use **`application/problem+json`**, not `application/json`. That tells the client "this is an error in the standard shape" **before it parses the body**.

ASP.NET Core's own helpers already do it: `Problem()`, `NotFound()`, `ValidationProblem()` and the automatic 400 all send `application/problem+json; charset=utf-8`. If you write the body yourself (as the deck's middleware does), you must set it correctly: see the ⚠️ in [§5.3](#53-writing-the-body).

### 4.3 Validation errors: `ValidationProblemDetails`

Validation failures add an **`errors` dictionary**: each key is a field name, each value is an **array of messages** for that field.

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

The built-in **`ValidationProblemDetails`** class produces exactly this shape, and **`[ApiController]` sends it automatically** when model binding or validation fails ([§8](#8-validation-errors)).

> ℹ️ The deck's example shows `Title` **and** `DueDate` errors in the same response. That only happens if both rules are **attributes**. In the demo, the DueDate rule lives in `IValidatableObject.Validate`, which **only runs after all attributes pass**: send `{"dueDate":"2020-01-01"}` without a title and you get only the `Title` error. Fix the title and send again to see the `DueDate` one.

### 4.4 Extra fields: extensions

Need a machine-readable **error code** for the frontend (e.g. to pick a translated message)? Add it to `Extensions`; it's written as a top-level JSON property.

```csharp
// 422 business error, built by ASP.NET Core's factory so "type" and "traceId" are filled in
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

> ⚠️ **`new ProblemDetails { … }` alone has no `type` and no `traceId`.** We first wrote this endpoint with `new ProblemDetails { Status = 422, … }`: the response came back **without** `type` and `traceId`. `ProblemDetailsFactory.CreateProblemDetails(...)` (or `Problem(...)`) fills them in.

> ℹ️ For 422, ASP.NET Core links to **RFC 4918** (WebDAV, where 422 was first defined). RFC 9110 §15.5.21 defines it too today. Either link is fine.

---

## 5. Global Exception Middleware

> ▶ **Run it:** `Session10.GlobalExceptionMiddleware` in [`Demo`](Demo/Session10.GlobalExceptionMiddleware/Middleware/GlobalExceptionMiddleware.cs) — `dotnet run --project Session10.GlobalExceptionMiddleware`, then send the requests in `Session10.GlobalExceptionMiddleware.http` **from top to bottom**.

### 5.1 Why one place?

Without it, **every** action needs the same `try`/`catch`, and they drift apart: one returns text, one returns JSON, one forgets to log. Instead, **catch all exceptions in one middleware** at the front of the pipeline and turn them into ProblemDetails.

Middleware was introduced in [Session 08 §4](../Session08/dotnet-backend-session-08-notes.md#4-the-middleware-pipeline): each one calls `next` to run the rest of the pipeline. If the exception handler wraps `await _next(context)` in a `try`, **every exception thrown later in the pipeline lands in its `catch`**.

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

The deck's class, as used in the demo (namespaces added; the `when (HasStarted)` filter is explained below):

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

| Part | What it does |
|---|---|
| `RequestDelegate _next` | "The rest of the pipeline". The framework passes it to the constructor. |
| `ILogger<…>` | Writes to the console (and later to files, Seq, Application Insights…). Injected by DI ([Session 08 §6](../Session08/dotnet-backend-session-08-notes.md#6-dependency-injection)). |
| `InvokeAsync(HttpContext)` | Called once per request. The method name is a **convention**: ASP.NET Core looks for `Invoke` or `InvokeAsync`. |
| Specific `catch` blocks | Expected errors: a known status code, the exception's message as `detail`. |
| `catch (Exception)` last | Unexpected errors: **log everything**, send a **generic** message. |

**Catch order matters:** C# picks the **first** matching `catch`, so specific types go first and `Exception` last ([Session 04 §6.3](../Session04/dotnet-backend-session-04-notes.md#63-catch-order-specific-first)).

```mermaid
flowchart TD
    E["Exception thrown"] --> H{"Response<br/>already started?"}
    H -->|"yes"| RT["log + rethrow<br/>connection aborted"]
    H -->|"no"| N{"NotFoundException?"}
    N -->|"yes"| R404["404"]
    N -->|"no"| F{"Forbidden<br/>Exception?"}
    F -->|"yes"| R403["403"]
    F -->|"no"| C{"Conflict<br/>Exception?"}
    C -->|"yes"| R409["409"]
    C -->|"no"| V{"Validation<br/>Exception?"}
    V -->|"yes"| R422["422"]
    V -->|"no"| R500["log it<br/>500 generic"]
```

> 🆕 **`when (context.Response.HasStarted)`**: if part of the response was **already sent** (e.g. a streaming endpoint fails halfway), you **can't** change the status code any more; trying throws another exception. The filter logs it and rethrows so the server aborts the connection. ASP.NET Core's built-in handler does the same.

### 5.3 Writing the body

The deck's helper:

```csharp
private static async Task WriteProblemDetails(HttpContext ctx, int status, string title, string detail)
{
    ctx.Response.StatusCode = status;
    ctx.Response.ContentType = "application/problem+json";
    var problem = new ProblemDetails { Status = status, Title = title, Detail = detail };
    await ctx.Response.WriteAsJsonAsync(problem);
}
```

**Why `WriteAsJsonAsync`?** A middleware has no `IActionResult` and no `return NotFound()`. It writes **straight to the response**: set the status code, then write the JSON.

> ⚠️ **Correction:** with the deck's code **as written**, the response is **`Content-Type: application/json; charset=utf-8`**, not `application/problem+json`. `WriteAsJsonAsync(value)` **overwrites** the content type you set on the line before. We ran it:
> ```text
> GET /deck/missing   → 404   Content-Type: application/json; charset=utf-8
> {"title":"Resource not found","status":404,"detail":"Task with ID 99 was not found."}
> ```
> Pass the content type **to** `WriteAsJsonAsync` instead:
> ```csharp
> await ctx.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, "application/problem+json");
> ```

> ⚠️ **Correction:** the deck says the body has `type`, `instance` and `traceId` ([§4.1](#41-the-fields)), but its helper only sets `status`, `title` and `detail` (see the output above). The demo adds the other three:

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

What the demo sends now:

| Request | Status | Body (`detail`) |
|---|---|---|
| `GET /api/tasks/999` | 404 | `Task with ID 999 was not found.` |
| `POST /api/tasks/2/complete` (second time) | 422 | `Task 2 is already completed.` |
| `PUT /api/tasks/3/title` `{"title":"read the course rules"}` | 409 | `Another task is already called 'read the course rules'.` |
| `DELETE /api/tasks/1` | 403 | `Task 1 is pinned and can't be deleted.` |
| `GET /api/tasks/crash` | 500 | `Please contact support with your traceId.` |

All with `Content-Type: application/problem+json`.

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
         at Session10.GlobalExceptionMiddleware.Services.TaskService.Crash() in …\TaskService.cs:line 65
```

```mermaid
flowchart LR
    U["User sees<br/>#quot;error, traceId 00-09a4…#quot;"] --> SUP["Support ticket<br/>with the traceId"]
    SUP --> DEV["Developer searches<br/>the logs"]
    DEV --> LOG["Log entry<br/>full stack trace"]
    LOG --> FIX["Bug found<br/>and fixed"]
```

**The password never left the server.** That's the whole point.

> ℹ️ The traceId format `00-<32 hex>-<16 hex>-00` is the **W3C Trace Context** id (`Activity.Current.Id`). Monitoring tools (Application Insights, OpenTelemetry) use the same id, so one search finds the request everywhere.

### 5.5 Registration order

**Middleware runs in the order it's registered.** The exception handler must be **first**, so everything after it is inside its `try`.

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

- Registered **after** routing → a routing exception escapes it.
- Registered **after** auth → an auth exception escapes it.
- At the **very top** → it catches everything downstream.

The demo `Session10.CommonMistakes` proves it: a middleware that throws **before** the handler returns `500 text/plain` with a full stack trace (in Development); the same middleware **after** it returns a clean ProblemDetails ([§10](#10-common-mistakes)).

> ℹ️ The deck's `Program.cs` also calls `app.UseRouting()`. Since .NET 6, `WebApplication` adds routing for you, so you can leave it out (it's harmless). If you do write it, keep the exception handler **above** it.

> ℹ️ In **Development**, ASP.NET Core quietly adds the **Developer Exception Page** at the very start of the pipeline. It only sees exceptions that **your** handler didn't catch. That's why an escaped exception shows a stack trace on your machine but an **empty 500** in Production.

---

## 6. Custom Exception Types

> ▶ **Run it:** `Session10.GlobalExceptionMiddleware` in [`Demo`](Demo/Session10.GlobalExceptionMiddleware/Services/TaskService.cs) — the same project as §5.

For the middleware to pick the right status code, it must **tell exceptions apart**. A small exception hierarchy does that: **no strings, no booleans, no nullable returns**. (Custom exceptions in plain C#: [Session 04 §6.6](../Session04/dotnet-backend-session-04-notes.md#66-custom-exception-types).)

### 6.1 The domain exception hierarchy

```csharp
// Exceptions/DomainExceptions.cs
namespace Session10.GlobalExceptionMiddleware.Exceptions;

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

> ℹ️ **The deck's slides don't agree on `ValidationException`:**
> - Slide 14's hierarchy has only `NotFoundException`, `ConflictException` and `ForbiddenException`, but the slide 10 middleware catches `ValidationException`. With only slide 14's classes it **doesn't compile**: `error CS0246: The type or namespace name 'ValidationException' could not be found`. The lab (step 1) does create it.
> - Slide 5 says **validation errors are 400**, but the middleware sends `ValidationException` as **422**. In the deck's design, `ValidationException` means **"a business rule failed"** (422); real **input** validation (400) is done by `[ApiController]` before your code runs ([§8](#8-validation-errors)). Check with the instructor; [§7](#7--the-built-in-way-iexceptionhandler) uses the clearer name `BusinessRuleException`.

> ⚠️ **Name clash:** .NET already has `System.ComponentModel.DataAnnotations.ValidationException`. If a file has `using System.ComponentModel.DataAnnotations;` (common in model classes) **and** your `Exceptions` namespace, the compiler can't choose:
> ```text
> error CS0104: 'ValidationException' is an ambiguous reference between
> 'Session10.GlobalExceptionMiddleware.Exceptions.ValidationException' and
> 'System.ComponentModel.DataAnnotations.ValidationException'
> ```
> Remove the extra `using`, or name your class `BusinessRuleException`.

### 6.2 Throw from the service layer

The service **decides** what's wrong; it doesn't know about HTTP. It just throws the right exception type:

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

**`GetById` now returns `TaskItem`, never `TaskItem?`.** Callers don't need a null check: if it returns, the task exists.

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

Compare with Session 08's controller, which had to check for `null` itself:

| Session 08 | Session 10 |
|---|---|
| `TaskItem? GetById(int id)` in the service | `TaskItem GetById(int id)`: throws if missing |
| `if (task is null) return NotFound();` in every action | Nothing: the middleware maps `NotFoundException` → 404 |
| `BadRequest("Title is required.")` → **plain text** | ProblemDetails everywhere |

### 6.4 Design principle

> **"Throw from the service layer. Handle in middleware. The controller should never see a try-catch block."**

Controllers are **thin translators** between HTTP and domain logic ([Session 08 §5](../Session08/dotnet-backend-session-08-notes.md#5-layered-architecture)). If they manage exception flow, they're doing too much.

| Layer | Its job with errors |
|---|---|
| **Service** | Decide something is wrong → `throw new XxxException("…")` |
| **Controller** | Nothing |
| **Middleware** | Map exception type → status code, write ProblemDetails, log unexpected ones |

---

## 7. 🆕 The Built-in Way: `IExceptionHandler`

> ▶ **Run it:** `Session10.ExceptionHandler` in [`Demo`](Demo/Session10.ExceptionHandler/Handlers/DomainExceptionHandler.cs) — `dotnet run --project Session10.ExceptionHandler`, then send the requests in `Session10.ExceptionHandler.http`.

The deck's hand-written middleware is great for **understanding** how it works. Since **.NET 8**, ASP.NET Core has the same thing **built in**, and that's what Microsoft's docs recommend for new projects. Same result, less code to own.

### 7.1 Register the services

```csharp
builder.Services.AddProblemDetails(options =>
{
    // Runs for EVERY ProblemDetails the app writes: add "instance" everywhere.
    options.CustomizeProblemDetails = ctx =>
        ctx.ProblemDetails.Instance ??= ctx.HttpContext.Request.Path;
});
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
```

| Call | What it adds |
|---|---|
| `AddProblemDetails()` | `IProblemDetailsService`: writes ProblemDetails with `type`, `traceId` and `application/problem+json` for you |
| `CustomizeProblemDetails` | One place to add fields to **every** error the app produces |
| `AddExceptionHandler<T>()` | Your `IExceptionHandler`. Register several: they're tried **in registration order** |

### 7.2 One base class + one handler

Instead of one `catch` per exception, give the exceptions a **base class that knows its own status code**:

```csharp
public abstract class DomainException : Exception
{
    protected DomainException(string message, int statusCode, string title) : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }

    public int StatusCode { get; }
    public string Title { get; }
}

public class NotFoundException(string message)
    : DomainException(message, StatusCodes.Status404NotFound, "Resource not found");

public class ConflictException(string message)
    : DomainException(message, StatusCodes.Status409Conflict, "Conflict");

public class BusinessRuleException(string message)
    : DomainException(message, StatusCodes.Status422UnprocessableEntity, "Business rule violated");
```

(`class X(string message) : Base(...)` is a **primary constructor**, C# 12+.)

The handler has **one** method. Return **`true`** = "I handled it"; **`false`** = "not mine, try the next handler".

```csharp
public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
{
    if (exception is not DomainException domain)
    {
        _logger.LogError(exception, "Unhandled exception");      // see the ⚠️ below
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Title = "An unexpected error occurred.",
                Detail = "Please contact support with your traceId.",
            },
        });
    }

    httpContext.Response.StatusCode = domain.StatusCode;
    return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
    {
        HttpContext = httpContext,
        Exception = exception,
        ProblemDetails = new ProblemDetails { Status = domain.StatusCode, Title = domain.Title, Detail = domain.Message },
    });
}
```

**Add a new error = add a new class.** The handler never changes.

> ⚠️ **.NET 10 change:** when an `IExceptionHandler` returns `true`, ASP.NET Core **no longer logs the exception** for you (it did in .NET 8 and 9). We checked: with the `_logger.LogError` line removed, a 500 left **no `fail:` line** in the console at all. **Log unexpected exceptions yourself.**

### 7.3 The pipeline

```csharp
var app = builder.Build();

app.UseExceptionHandler();     // FIRST: catches, asks your IExceptionHandlers, else a generic 500
app.UseStatusCodePages();      // empty 4xx/5xx (e.g. an unknown URL) get a ProblemDetails body too

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
```

```mermaid
flowchart TD
    EX["Exception"] --> UEH["UseExceptionHandler"]
    UEH --> H1{"Handler 1<br/>TryHandleAsync"}
    H1 -->|"true"| DONE["Response sent"]
    H1 -->|"false"| H2{"Handler 2<br/>TryHandleAsync"}
    H2 -->|"true"| DONE
    H2 -->|"false"| DEF["Default:<br/>500 ProblemDetails"]
```

What the demo returns:

| Request | Status | `title` |
|---|---|---|
| `GET /api/tasks/999` | 404 | `Resource not found` |
| `POST /api/tasks/1/complete` | 422 | `Business rule violated` |
| `POST /api/tasks` `{"title":"read the course rules"}` | 409 | `Conflict` |
| `GET /api/tasks/crash` | 500 | `An unexpected error occurred.` |
| `GET /api/nothing-here` | 404 | `Not Found` (from `UseStatusCodePages`) |

Every one has `type`, `instance` (from `CustomizeProblemDetails`) and `traceId`, with `Content-Type: application/problem+json`.

### 7.4 Which one should I use?

| | Hand-written middleware (deck) | `IExceptionHandler` (built in) |
|---|---|---|
| Lines you write | Middleware + body writer | One small handler |
| `type`, `traceId`, `problem+json` | You add them yourself | Automatic |
| Several handlers | One big `try`/`catch` | One class per concern, tried in order |
| Logging | You log | You log (.NET 10) |
| Good for | **Learning how it works** (this course's lab) | Real projects |

```mermaid
flowchart TD
    Q{"What are you<br/>doing?"} -->|"the lab and<br/>assignment"| D["Hand-written<br/>GlobalExceptionMiddleware"]
    Q -->|"a new real<br/>project"| B["AddProblemDetails +<br/>IExceptionHandler"]
    B --> T["Both: throw domain<br/>exceptions from services"]
    D --> T
```

---

## 8. Validation Errors

> ▶ **Run it:** `Session10.ValidationErrors` in [`Demo`](Demo/Session10.ValidationErrors/Program.cs) — `dotnet run --project Session10.ValidationErrors`, then send the requests in `Session10.ValidationErrors.http`.

### 8.1 How `[ApiController]` handles validation

With `[ApiController]`, ASP.NET Core **checks the model before your action runs**. If a rule fails, the action is **never called**: the client gets a 400 ValidationProblemDetails.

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
    VAL -->|"invalid"| F["InvalidModelState<br/>ResponseFactory"]
    F --> R400["400<br/>ValidationProblemDetails"]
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

(`instance` and `errorCode` come from [§8.3](#83--add-fields-to-every-problemdetails-customizeproblemdetails); the rest is the default.)

**Bad JSON is a validation error too.** `{"title":"Write the notes","priority":"high"}`:

```json
"errors": {
  "request": ["The request field is required."],
  "$.priority": ["The JSON value could not be converted to System.Int32. Path: $.priority | LineNumber: 0 | BytePositionInLine: 48."]
}
```

The key is a **JSON path** (`$.priority`), and because the body couldn't be read at all, the whole parameter (`request`) is reported missing.

### 8.2 The deck's custom response factory

You can replace the response with `InvalidModelStateResponseFactory`:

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

The factory runs **before** your action: invalid models never reach your code.

> ⚠️ **Correction:** this factory makes the response **worse**, not better. It builds the object by hand, so it **loses `type` and `traceId`**. The demo keeps the deck's version under `/api/deck-style/…` so you can compare:
> ```text
> POST /api/deck-style/tasks  {"title":"Go","priority":9}   → 400
> {"title":"One or more validation errors occurred.","status":400,
>  "errors":{"Title":["…"],"Priority":["The field Priority must be between 1 and 5."]}}
> ```
> The **default** (no factory at all) already produces the shape on the deck's slide 8, **plus** `type` and `traceId`. If you do need a factory, build the body with ASP.NET Core's `ProblemDetailsFactory`:
> ```csharp
> var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
> ValidationProblemDetails problem = factory.CreateValidationProblemDetails(
>     context.HttpContext, context.ModelState, statusCode: StatusCodes.Status400BadRequest);
> return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
> ```

### 8.3 🆕 Add fields to every ProblemDetails: `CustomizeProblemDetails`

Most of the time you don't want a **different** shape, just **one more field** (an `errorCode`, the `instance`). Do it **once** for every error:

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

This runs for the automatic 400, `ValidationProblem()`, `Problem()`, `NotFound()` and the [§7](#7--the-built-in-way-iexceptionhandler) handler: **one place, every error the same**.

### 8.4 A rule only code can check

Some rules need code, e.g. "the due date must be in the future" (it depends on **today**). Add the error to `ModelState` and return `ValidationProblem`:

```csharp
[HttpPost]
public IActionResult Create(CreateTaskRequest request)
{
    if (request.DueDate is not null && request.DueDate.Value.Date <= DateTime.UtcNow.Date)
    {
        ModelState.AddModelError(nameof(request.DueDate), "DueDate must be in the future.");
        return ValidationProblem(ModelState);
    }
    return Created("/api/tasks/1", new { id = 1, request.Title, request.Priority, request.DueDate });
}
```

```text
POST /api/tasks  {"title":"Write the notes","dueDate":"2020-01-01"}   → 400
"errors":{"DueDate":["DueDate must be in the future."]}   (+ type, instance, traceId, errorCode)
```

> ⚠️ **`ValidationProblem(...)` does not call your `InvalidModelStateResponseFactory`.** We first put `instance` and `errorCode` inside the factory: the automatic 400 had them, but `ValidationProblem(ModelState)` (and even `ValidationProblem()`) came back **without** them. `CustomizeProblemDetails` (§8.3) covers both, which is why the demo uses it.

| Where the rule lives | Runs when | Error shape |
|---|---|---|
| Attribute (`[Required]`, `[Range]`) | Before the action, all together | Automatic 400 |
| `IValidatableObject.Validate` | Before the action, **after** all attributes pass | Automatic 400 |
| Code in the action + `ValidationProblem(ModelState)` | Inside the action | 400, same shape |
| Business rule in the service → `throw` | Inside the service | 422 via the exception handler |

---

## 9. Debugging Error Handling

| Symptom | Where to look | Visual Studio 2026 | VS Code |
|---|---|---|---|
| A 500 you didn't expect | The API's console: the `fail:` line and stack trace | **Output** window → *ASP.NET Core Web Server* | **Debug Console** / terminal |
| Find the log for a client's error | Search the log for the response's `traceId` | **Ctrl+F** in Output | **Ctrl+F** in the terminal |
| Stop where the exception is thrown | Turn on first-chance exceptions | **Exception Settings** (`Ctrl+Alt+E`) → tick **Common Language Runtime Exceptions** | **Breakpoints** panel → tick **All Exceptions** |
| Which `catch` ran? | Breakpoint in each `catch` of the middleware / in `TryHandleAsync` | **F9**, send the request, **F10** | Same |
| `Content-Type` is `application/json` | The last argument of `WriteAsJsonAsync` | Read the response headers in the `.http` result | Same (REST Client shows headers) |
| Exception escapes your handler | Order of `app.Use…` lines in `Program.cs` | Breakpoint on the handler's `try`: is it hit? | Same |
| No `type`/`traceId` in the body | `new ProblemDetails { … }` built by hand | Use `Problem()` / `ProblemDetailsFactory` / `IProblemDetailsService` | Same |

> **Try it:** in `Session10.GlobalExceptionMiddleware`, put a breakpoint on `throw new NotFoundException(...)` in `TaskService.GetById` and one on the `catch (NotFoundException ex)` line of the middleware. Send `GET /api/tasks/999`, press **F5** at the first breakpoint, and watch execution **jump straight from the service to the middleware**: the controller's `return Ok(...)` never runs.

> ℹ️ With **Break when thrown** turned on, the debugger stops on **every** exception, even ones the middleware will handle nicely. That's expected: press **F5** to continue.

Docs: [Debug ASP.NET Core (VS)](https://learn.microsoft.com/visualstudio/debugger/how-to-enable-debugging-for-aspnet-applications) · [Manage exceptions with the debugger](https://learn.microsoft.com/visualstudio/debugger/managing-exceptions-with-the-debugger) · [Debugging C# in VS Code](https://code.visualstudio.com/docs/csharp/debugging)

---

## 10. Common Mistakes

> ▶ **Run it:** `Session10.CommonMistakes` in [`Demo`](Demo/Session10.CommonMistakes/Controllers/WrongController.cs) — `dotnet run --project Session10.CommonMistakes` (Web API, port 5104) and its `.http` file. Every ❌ request has a ✅ twin.

| # | Mistake | What goes wrong (what the demo returns) | Do this instead |
|---|---|---|---|
| 1 | `try`/`catch` in every controller action | Duplicated, inconsistent error code in every action | One exception handler, no `try`/`catch` in controllers |
| 2 | `throw new Exception("not found")` | Nobody can tell it from a crash → **500** `text/plain` `Task 99 does not exist.` | `throw new NotFoundException(...)` → **404** |
| 3 | `StatusCode(500, ex.Message)` | The message is sent to the client: `{"error":"Timeout connecting to Server=prod-db-01;User=sa;Password=Secr3t!"}` | Log `ex`; send a generic `detail` + `traceId` |
| 4 | `catch { return Ok(empty list); }` | Database down, client sees **200 `[]`**: the failure is invisible | Don't catch what you can't handle; let it become a 500 |
| 5 | Choosing the code from the message text: `ex.Message.Contains("not found")` | The message says "does not exist" → **500** instead of 404 | Match on the exception **type** |
| 6 | Exception handler registered after other middleware | Their exceptions escape: **500 `text/plain` + stack trace** (Development) | `UseMiddleware<GlobalExceptionMiddleware>()` / `UseExceptionHandler()` **first** |
| 7 | `ContentType = "application/problem+json"` then `WriteAsJsonAsync(problem)` | The header is reset to **`application/json; charset=utf-8`** | `WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, "application/problem+json")` |
| 8 | `new ProblemDetails { … }` returned from a controller | No `type`, no `traceId` | `Problem(...)` or `ProblemDetailsFactory.CreateProblemDetails(...)` |
| 9 | A custom `InvalidModelStateResponseFactory` built by hand | Loses `type` and `traceId` | Keep the default, or use `ProblemDetailsFactory`; add fields with `CustomizeProblemDetails` |
| 10 | Relying on .NET to log handled exceptions (`IExceptionHandler`) | .NET 10 logs **nothing** once a handler returns `true` | `_logger.LogError(ex, …)` in the handler |
| 11 | Your own `ValidationException` next to `using System.ComponentModel.DataAnnotations;` | **CS0104** ambiguous reference | Remove the `using`, or call it `BusinessRuleException` |
| 12 | `throw ex;` when rethrowing | The stack trace restarts at the `throw` line | `throw;` ([Session 04 §6.5](../Session04/dotnet-backend-session-04-notes.md#65-re-throwing-throw-not-throw-ex)) |

```mermaid
flowchart TD
    Q{"Can I do something<br/>useful about it here?"} -->|"yes: retry,<br/>fallback"| C["catch it here"]
    Q -->|"no"| T{"Is it an<br/>expected outcome?"}
    T -->|"yes: not found,<br/>conflict, rule"| D["throw a<br/>domain exception"]
    T -->|"no: a bug,<br/>a crash"| L["let it fly<br/>handler logs + 500"]
```

---

## 11. Summary

- **Never expose stack traces or exception messages** to clients. Log them on the server with `ILogger`.
- **Three categories:** validation (**400**), business rule (**422**), unexpected (**500**). 4xx = the client must act; 5xx = the server broke.
- **ProblemDetails** (RFC 7807 → 🆕 **RFC 9457**) is the standard error shape: `type`, `title`, `status`, `detail`, `instance`, plus extensions like `traceId` and `errors`. Send it as **`application/problem+json`**.
- **One exception handler** at the **front** of the pipeline keeps every controller free of `try`/`catch`. Order matters: register it **first**.
- **Throw from the service, handle in middleware.** Domain exception **types** (`NotFoundException`, `ConflictException`…) decide the status code, not strings or nulls.
- ⚠️ `WriteAsJsonAsync(problem)` resets the content type: pass `"application/problem+json"` as an argument.
- The **`traceId`** in the response matches the log entry: support can find the real error without the client ever seeing it.
- `[ApiController]` returns **400 ValidationProblemDetails** automatically; the default is already good. Add fields with 🆕 **`CustomizeProblemDetails`**.
- 🆕 Since .NET 8: **`AddProblemDetails` + `IExceptionHandler` + `UseExceptionHandler()`** do all of this built in. In .NET 10, **log** in your handler yourself.

---

## 12. Lab: Add Error Handling to the Task API

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-10-lab.md`](Lab/dotnet-backend-session-10-lab.md#part-1--in-session-lab-add-error-handling-to-the-task-api) — steps, skeletons, a Postman test table and hints. There is **no solution project**.

Starting from the Task API built in Session 08, add structured error handling (25 minutes on the agenda):

1. Create `NotFoundException` and `ValidationException` classes in an `Exceptions/` folder.
2. Implement `GlobalExceptionMiddleware` with `catch` blocks for both exception types plus a catch-all.
3. Register it in `Program.cs` **before** all other middleware.
4. Update `TaskService.GetById` to **throw** `NotFoundException` instead of returning `null`.
5. In Postman: `GET /api/tasks/999` should return a clean **404** ProblemDetails JSON body.
6. Deliberately throw an unhandled `Exception` and verify the response contains **no stack trace**.

```mermaid
flowchart LR
    E["Exceptions/<br/>two classes"] --> M["Middleware/<br/>GlobalExceptionMiddleware"]
    M --> P["Program.cs<br/>register first"]
    P --> S["TaskService<br/>throw, not null"]
    S --> T["Postman<br/>404 + 500 checks"]
```

---

## 13. Assignment: ProblemDetails Everywhere

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-10-lab.md`](Lab/dotnet-backend-session-10-lab.md#part-2--take-home-assignment-problemdetails-everywhere) — design table, skeletons, hints and a Postman checklist. No solution code is given.

Extend your Task API with global error handling and structured ProblemDetails responses.

**What to build:**

- [ ] Create a `NotFoundException` class and wire it to a **404** response in `GlobalExceptionMiddleware`.
- [ ] Create a `ConflictException` class and throw it from `TaskService.Create` if a task with the same title already exists — wire it to **409**.
- [ ] Register the middleware in `Program.cs` as the **first** item in the pipeline.
- [ ] Remove all `try`/`catch` blocks from your controller — let the middleware handle them.

**Acceptance criteria:**

- [ ] `GET /api/tasks/999` returns **404** with a valid ProblemDetails JSON body.
- [ ] `POST /api/tasks` with a duplicate title returns **409** with a ProblemDetails body.
- [ ] An unhandled `Exception` returns **500** with a generic message — **no stack trace** in the response.
- [ ] All error responses use **`Content-Type: application/problem+json`** (watch the ⚠️ in [§5.3](#53-writing-the-body)).

**Bonus:** add a `DueDateInPastException` that fires in `TaskService.Create` when the due date is in the past. Return **422 Unprocessable Entity** with a descriptive `detail` field.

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

- Session 11 covers how to **evolve** your API without breaking existing clients: URL-based and header-based versioning with the **Asp.Versioning** NuGet package.
- What happens when a client calls a **deprecated or removed** version: another error your API must answer cleanly.
- After Session 11, your Task API supports **multiple versions** side by side.

**To do:**

- [ ] Finish the lab ([§12](#12-lab-add-error-handling-to-the-task-api)) and the assignment ([§13](#13-assignment-problemdetails-everywhere)), and push them.
- [ ] Make sure **every** error path in your Task API returns a ProblemDetails body with the correct status code and `application/problem+json`.
- [ ] Add a Postman test per error ([Session 09 §7](../Session09/dotnet-backend-session-09-notes.md#7-testing-status-codes-in-postman)) that checks the status **and** the `Content-Type` header.
- [ ] Think: you rename a JSON field in a response. Which clients break, and how could you avoid it?

**Think about:**

1. A client sends `{"title": ""}`. Who answers: your service, the middleware, or `[ApiController]`? With which code?
2. Why must the exception middleware be registered first?
3. The database is down. What does the client see, and what do you see?
4. Your middleware sets `ContentType = "application/problem+json"` and then calls `WriteAsJsonAsync(problem)`. What `Content-Type` does the client get?
5. Why throw `NotFoundException` instead of returning `null` from the service?
6. A user reports "I got an error". What do you ask them for?

<details>
<summary>Answers</summary>

1. `[ApiController]`, **before** your action runs, if `Title` has `[Required]`/`[MinLength]`: **400** ValidationProblemDetails (§8.1). Your code never sees it.
2. Middleware only catches exceptions from what runs **after** it. Registered later, exceptions thrown earlier escape it and become raw 500s (with a stack trace in Development) (§5.5).
3. The client: **500**, `title` "An unexpected error occurred.", a generic `detail` and a `traceId`. You: the full exception and stack trace in the log, with the same `traceId` (§5.4).
4. `application/json; charset=utf-8`: `WriteAsJsonAsync(value)` overwrites it. Pass the content type as an argument (§5.3).
5. The **type** carries the meaning ("not found" → 404) all the way to the handler; callers don't need null checks; the controller stays one line (§6.2).
6. The **`traceId`** from the response body, so you can find their exact request in the logs (§5.4).

</details>

---

## 15. Links

**Problem Details and error handling**

| Topic | Link |
|---|---|
| Handle errors in ASP.NET Core web APIs | <https://learn.microsoft.com/aspnet/core/web-api/handle-errors> |
| Handle errors in ASP.NET Core (`UseExceptionHandler`, `IExceptionHandler`, `AddProblemDetails`) | <https://learn.microsoft.com/aspnet/core/fundamentals/error-handling> |
| .NET 10: exception handler diagnostics suppressed | <https://learn.microsoft.com/dotnet/core/compatibility/aspnet-core/10/exception-handler-diagnostics-suppressed> |
| RFC 9457: Problem Details for HTTP APIs | <https://www.rfc-editor.org/rfc/rfc9457> |
| RFC 7807 (replaced by 9457) | <https://www.rfc-editor.org/rfc/rfc7807> |
| `ProblemDetails` class | <https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.problemdetails> |
| `IProblemDetailsService` | <https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.iproblemdetailsservice> |
| `HttpResponseJsonExtensions.WriteAsJsonAsync` | <https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpresponsejsonextensions.writeasjsonasync> |

**Middleware, logging and tracing**

| Topic | Link |
|---|---|
| Write custom ASP.NET Core middleware | <https://learn.microsoft.com/aspnet/core/fundamentals/middleware/write> |
| Middleware order | <https://learn.microsoft.com/aspnet/core/fundamentals/middleware/#middleware-order> |
| Logging in .NET and ASP.NET Core | <https://learn.microsoft.com/aspnet/core/fundamentals/logging> |
| W3C Trace Context (the `traceId` format) | <https://www.w3.org/TR/trace-context/> |
| Best practices for exceptions | <https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions> |

**Validation**

| Topic | Link |
|---|---|
| Model validation | <https://learn.microsoft.com/aspnet/core/mvc/models/validation> |
| `[ApiController]` automatic 400 responses | <https://learn.microsoft.com/aspnet/core/web-api/#automatic-http-400-responses> |
| `ApiBehaviorOptions.InvalidModelStateResponseFactory` | <https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.apibehavioroptions.invalidmodelstateresponsefactory> |

**Testing and debugging**

| Topic | Link |
|---|---|
| `.http` files in Visual Studio | <https://learn.microsoft.com/aspnet/core/test/http-files> |
| Manage exceptions with the debugger (VS) | <https://learn.microsoft.com/visualstudio/debugger/managing-exceptions-with-the-debugger> |
| Debugging C# in VS Code | <https://code.visualstudio.com/docs/csharp/debugging> |
| Postman: write scripts and tests | <https://learning.postman.com/docs/tests-and-scripts/write-scripts/test-scripts/> |
