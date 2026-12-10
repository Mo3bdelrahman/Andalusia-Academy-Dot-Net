# Session 08 — First .NET Web API & Project Architecture (Study Notes)

> **Course:** Backend Development with .NET — Andalusia Academy
> **Session:** 08 · Week 2 · 2.5 hours
> **Source deck:** <https://seifmansour.com/courses/dotnet-backend/8>
> The first real **ASP.NET Core Web API**. The project structure, the **middleware pipeline**, the **Controller → Service → Repository** layers and **dependency injection** you set up today are used in **every session that follows**.

> ℹ️ **These notes use .NET 10 and C# 14.** Everything in the deck works on .NET 10, except where marked ⚠️ **Correction**. Newer syntax you can also use is marked 🆕. Every code sample and every HTTP response here was run on the .NET 10 SDK (10.0.405). Extra detail beyond the deck comes from the official Microsoft Learn docs (see [Links](#15-links)).

> Diagrams are written in **Mermaid**. They render on GitHub, Azure DevOps Wiki, Notion, and in VS Code with the *Markdown Preview Mermaid Support* extension.

> ℹ️ The deck says **Week 2**, but Session 07 was Week 4. Check the order with the instructor.

---

## Table of Contents

1. [Session Goals & Agenda](#1-session-goals--agenda)
2. [Before You Start](#2-before-you-start) · [Practice projects](#23-practice-projects-for-this-session)
3. [Tour of the Generated Project](#3-tour-of-the-generated-project)
4. [The Middleware Pipeline](#4-the-middleware-pipeline)
5. [Layered Architecture](#5-layered-architecture)
6. [Dependency Injection](#6-dependency-injection)
7. [Your First Controller](#7-your-first-controller)
8. [Debugging a Web API](#8-debugging-a-web-api)
9. [Common Mistakes](#9-common-mistakes)
10. [Summary](#10-summary)
11. [Lab: First TasksController](#11-lab-first-taskscontroller)
12. [Code Review & Discussion](#12-code-review--discussion)
13. [Assignment: BooksApi](#13-assignment-booksapi)
14. [Before Next Session](#14-before-next-session)
15. [Links](#15-links)

---

## 1. Session Goals & Agenda

By the end of the session you should be able to:

- **Create and run** a .NET Web API project from scratch using the CLI.
- **Explain every file** produced by `dotnet new webapi`.
- Describe the **layered architecture** (Controllers, Services, Repositories) and why each layer exists.
- Explain **dependency injection**, how .NET's container works, and the **three service lifetimes**.
- Write a working **`TasksController`** with GET and POST endpoints using in-memory data.

**How today's pieces fit together:** a request goes through the **middleware pipeline**, reaches a **controller**, which uses a **service** and a **repository**. **DI** connects them all.

```mermaid
flowchart LR
    REQ["HTTP request"] --> MW["§4 Middleware<br/>pipeline"]
    MW --> CT["§7 Controller"]
    CT --> SV["§5 Service"]
    SV --> RP["§5 Repository"]
    DI["§6 DI container"] -.->|"creates"| CT
    DI -.->|"creates"| SV
    DI -.->|"creates"| RP
```

| Time | Topic | Type | Duration |
|---|---|---|---|
| 0:00 | Tour of the generated project | Demo | 20 min |
| 0:20 | Middleware pipeline explained | Theory | 15 min |
| 0:35 | Layered architecture — the why | Theory | 20 min |
| 0:55 | Dependency injection in .NET | Theory + Demo | 25 min |
| 1:20 | Break | — | 10 min |
| 1:30 | Build the first `TasksController` | Lab | 40 min |
| 2:10 | Code review & discussion | Discussion | 20 min |

---

## 2. Before You Start

### 2.1 Running a Web API

Until now every program was a **console app**: it ran, printed, and stopped. A **Web API keeps running** and waits for HTTP requests. You stop it with **Ctrl+C**.

| Way | How |
|---|---|
| Visual Studio 2026 | Set the project as startup project → pick the **http** profile in the toolbar → **Ctrl+F5** (or **F5** to debug) |
| VS Code / terminal | `dotnet run --project <Project>` → the console prints `Now listening on: http://localhost:5080` |
| Watch mode | `dotnet watch --project <Project>`: restarts (or hot-reloads) when you save a file |

```mermaid
flowchart LR
    subgraph CON["Console app (Sessions 03–07)"]
        direction TB
        C1["start"] --> C2["run Program.cs"] --> C3["print + exit"]
    end
    subgraph WEB["Web API (from today)"]
        direction TB
        W1["start"] --> W2["listen on a port"]
        W2 --> W3["handle a request"]
        W3 -->|"next request"| W2
        W2 -->|"Ctrl+C"| W4["stop"]
    end
    CON ~~~ WEB
```

> ℹ️ Running with the **http** profile prints `warn: Failed to determine the https port for redirect.` This is harmless: `UseHttpsRedirection` has no HTTPS port to send you to. Use the **https** profile (after `dotnet dev-certs https --trust`, see [Session 02 §2.3](../Session02/dotnet-backend-session-02-notes.md#23-trust-the-https-development-certificate)) if you want the redirect to work.

### 2.2 Sending requests: `.http` files and Postman

A browser can only easily send **GET**. To test POST you need a tool:

| Tool | How |
|---|---|
| **`.http` file** (in the project) | Visual Studio 2026: click **Send request** above a request. VS Code: install the **REST Client** extension, then **Send Request**. |
| **Postman** | Set up in [Session 02 §5](../Session02/dotnet-backend-session-02-notes.md#5-postman--api-testing): pick the method, paste the URL, **Body → raw → JSON**, **Send**. |
| **curl** (terminal) | `curl -i http://localhost:5080/api/tasks` (`-i` shows the status line and headers) |

Every demo project in this session has a ready `.http` file with **every request from these notes**.

### 2.3 Practice projects for this session

Ready-made code is in this `Session08` folder, next to these notes (see [README.md](README.md)):

```text
Session08/
├── Demo/Session08.Demo.slnx                  ← one project per topic, with short comments
│   ├── Session08.TaskManagerApi              §3 §5 §7  Web API: layers + DI + TasksController   (port 5080)
│   ├── Session08.Middleware                  §4        Web app: middleware order + short-circuit (port 5081)
│   ├── Session08.DependencyInjection         §6        console: DI chain, swapping, lifetimes, captive dependency
│   └── Session08.CommonMistakes              §9        console: each mistake ❌ then ✅
└── Lab/dotnet-backend-session-08-lab.md      ← lab + assignment walkthrough (no solution code)
```

| | Visual Studio 2026 | VS Code |
|---|---|---|
| Open | **File → Open → Project/Solution** → `Demo\Session08.Demo.slnx` | `code Session08` |
| Pick a demo | Right-click the project → **Set as Startup Project** | In the `Demo` folder: `dotnet run --project Session08.TaskManagerApi` |
| Run | `Ctrl+F5` | the command above, or `F5` → **C#** to debug |
| Send requests | Open the project's `.http` file → **Send request** | Same, with the REST Client extension |

> ℹ️ **No Lab solution this time.** The lab and the assignment are described step by step in [`Lab/dotnet-backend-session-08-lab.md`](Lab/dotnet-backend-session-08-lab.md). You build them in your own `TaskManagerApi` repository from [Session 02 §8](../Session02/dotnet-backend-session-02-notes.md#8-creating-your-first-repository).

---

## 3. Tour of the Generated Project

> ▶ **Run it:** `Session08.TaskManagerApi` in [`Demo`](Demo/Session08.TaskManagerApi/Program.cs) — `dotnet run --project Session08.TaskManagerApi`

### 3.1 Create the project

The deck creates the project with:

```bash
dotnet new webapi -n TaskManagerApi.Api
```

> ⚠️ **Correction:** on .NET 8 and later, that command creates a **Minimal API** project: no `Controllers` folder and no `WeatherForecastController`, just `app.MapGet("/weatherforecast", ...)` in `Program.cs`. This course uses **controllers**, so add `--use-controllers`:

```bash
dotnet new webapi -n TaskManagerApi.Api --use-controllers
```

```mermaid
flowchart TD
    Q{"dotnet new webapi"} -->|"no flag"| MIN["Minimal API<br/>app.MapGet(...) in Program.cs"]
    Q -->|"--use-controllers"| CTL["Controllers/ folder<br/>WeatherForecastController"]
    CTL --> US["✅ what this course uses"]
```

### 3.2 The generated files

```text
TaskManagerApi.Api/
├── Controllers/
│   └── WeatherForecastController.cs   # sample only: delete it
├── Properties/
│   └── launchSettings.json            # how the app starts on YOUR machine
├── appsettings.json                   # configuration values
├── appsettings.Development.json       # overrides used in Development
├── Program.cs                         # entry point: services + pipeline
├── TaskManagerApi.Api.csproj          # project file, NuGet package references
├── TaskManagerApi.Api.http            # 🆕 ready-made requests to send from the editor
└── WeatherForecast.cs                 # the sample's model: delete it too
```

```mermaid
flowchart TD
    P["TaskManagerApi.Api"] --> PC["Program.cs<br/>services + pipeline"]
    P --> CS[".csproj<br/>packages, net10.0"]
    P --> AS["appsettings.json<br/>configuration"]
    AS -->|"overridden by"| ASD["appsettings.Development.json"]
    P --> LS["Properties/launchSettings.json<br/>local ports, environment"]
    P --> HT[".http file<br/>test requests"]
    P --> SMP["WeatherForecast*<br/>sample: delete"]
```

| File | What it does | When you'll touch it |
|---|---|---|
| `Program.cs` | Registers services and builds the pipeline | Every session |
| `.csproj` | Target framework (`net10.0`) and NuGet packages | When you add a package (EF Core in Session 14) |
| `appsettings.json` | Settings: logging levels, later connection strings | Session 14 onwards |
| `appsettings.Development.json` | Values that **replace** `appsettings.json` values when the environment is `Development` | Local-only settings |
| `launchSettings.json` | Ports, profiles (`http`, `https`), `ASPNETCORE_ENVIRONMENT` — **used only on your machine**, never in production | To change the port |
| `.http` | Requests you send with one click | Every time you test |

> ⚠️ **Correction:** the deck says `appsettings.Development.json` is *"gitignored by default"*. It isn't: the `.gitignore` from `dotnet new gitignore` doesn't list it, and it gets committed with the project. **Never put secrets in either `appsettings` file**: use **User Secrets** or environment variables ([Session 02 §7.3](../Session02/dotnet-backend-session-02-notes.md#73-secrets-never-commit-them)).

**How settings are layered:** later sources win.

```mermaid
flowchart LR
    A["appsettings.json"] --> B["appsettings.Development.json<br/>(only in Development)"]
    B --> C["User Secrets<br/>(only in Development)"]
    C --> D["Environment variables"]
    D --> E["Command-line args"]
    E --> F["final value<br/>the LAST one wins"]
```

### 3.3 `Program.cs`: two phases

`Program.cs` has **two phases**, split by `builder.Build()`:

1. **Builder phase:** register every service in the **DI container** (§6).
2. **Pipeline phase:** add **middleware** in the order requests should flow through it (§4).

This is the real `Program.cs` that `dotnet new webapi --use-controllers` generates on .NET 10:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

```mermaid
flowchart TD
    A["WebApplication.CreateBuilder(args)"] --> B["builder.Services.Add…()<br/>Phase 1: register services"]
    B --> C["builder.Build()<br/>container is sealed"]
    C --> D["app.Use…() / app.Map…()<br/>Phase 2: build the pipeline"]
    D --> E["app.Run()<br/>listen for requests"]
```

| Line | Meaning |
|---|---|
| `AddControllers()` | Registers everything MVC controllers need |
| `AddOpenApi()` / `MapOpenApi()` | Generates a machine-readable description of your API at `/openapi/v1.json` |
| `UseHttpsRedirection()` | Redirects `http://` requests to `https://` |
| `UseAuthorization()` | Checks `[Authorize]` rules (you'll add them in a later session) |
| `MapControllers()` | Connects URLs to controller actions. **Without it every request is a 404.** |
| `app.Run()` | Starts the web server (Kestrel) and **blocks** until you press Ctrl+C |

> ⚠️ **Correction:** the deck's `Program.cs` uses `AddEndpointsApiExplorer()`, `AddSwaggerGen()`, `UseSwagger()` and `UseSwaggerUI()`. Those come from the **Swashbuckle** package, which the template **stopped including in .NET 9**. On .NET 10 the template uses the built-in **`AddOpenApi()` / `MapOpenApi()`** and has **no Swagger UI page**. Test with the `.http` file or Postman, or add a UI package yourself (Swashbuckle or Scalar) if the instructor asks.

> 🆕 **Minimal hosting model:** since .NET 6 there's no `Startup.cs`. Everything is in this one `Program.cs` file, as the deck says.

### 3.4 Environments

`ASPNETCORE_ENVIRONMENT` (set in `launchSettings.json`) tells the app where it runs. `app.Environment.IsDevelopment()` reads it.

| Environment | Set by | Typical behaviour |
|---|---|---|
| `Development` | `launchSettings.json` on your machine | Detailed error pages, OpenAPI document, DI scope validation (§6.5) |
| `Production` | default when nothing is set | No error details, no OpenAPI document |

### 3.5 Delete the sample

The first thing to do: **delete `WeatherForecastController.cs` and `WeatherForecast.cs`**. They're a scaffold sample with nothing to do with the course project. Also delete the `GET /weatherforecast/` request from the `.http` file.

---

## 4. The Middleware Pipeline

> ▶ **Run it:** `Session08.Middleware` in [`Demo`](Demo/Session08.Middleware/Program.cs) — `dotnet run --project Session08.Middleware`, then send the requests in its `.http` file and **watch the app's console**.

### 4.1 What middleware is

**Middleware is a piece of code that runs on every request, in a fixed order.** Each piece gets the request, can do some work, and then either **passes it on** to the next piece or **answers by itself**.

Think of airport security: every passenger goes through the same checkpoints in the same order. Any checkpoint can stop you.

| Term | Meaning | In the demo |
|---|---|---|
| **Middleware** | One component in the chain | The Logger, Timer and ApiKey lambdas |
| **Pipeline** | The whole ordered chain | Everything between `Build()` and `Run()` |
| **`next`** | "Call the next middleware" | `await next(context);` |
| **Short-circuit** | Answer without calling `next` | ApiKey returning 401 |
| **Terminal middleware** | One that never calls `next` | `branch.Run(...)` and the endpoints |
| **`HttpContext`** | The request + the response being built | `context.Request.Path`, `context.Response.StatusCode` |

### 4.2 In and back out

A middleware does work **before** `next()` (on the way in) and **after** `next()` (on the way out). So the request goes **down** the pipeline in the order you registered it, and the response comes **back up in the reverse order**.

```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("→ 1 Logger     in");
    await next(context);                    // everything after this runs on the way OUT
    Console.WriteLine($"← 1 Logger     out  status {context.Response.StatusCode}");
});
```

```mermaid
flowchart TD
    C1["Client: request"] -->|"in"| A1["1 Logger<br/>before next()"]
    A1 --> B1["2 Timer<br/>before next()"]
    B1 --> K1["3 ApiKey<br/>before next()"]
    K1 --> E["Endpoint<br/>your code runs"]
    E -->|"out"| K2["3 ApiKey<br/>after next()"]
    K2 --> B2["2 Timer<br/>after next()"]
    B2 --> A2["1 Logger<br/>after next()"]
    A2 --> C2["Client: response"]
```

What the demo prints for `GET /tasks`:

```text
=== GET /tasks ===
→ 1 Logger     in
→ 2 Timer      in
→ 3 ApiKey     in
  ✅ endpoint   GET /tasks runs
← 3 ApiKey     out
← 2 Timer      out  (took 4 ms)
← 1 Logger     out  status 200
```

- **In** order: 1 → 2 → 3. **Out** order: 3 → 2 → 1.
- That's why a **timer** or a **logger** wraps everything after it: it sees the request first and the finished response last.
- The Microsoft docs say it this way: the order you add middleware *"defines the order in which the middleware components are invoked on requests and the reverse order for the response."*

### 4.3 Short-circuiting

A middleware that **doesn't call `next`** ends the request right there. Nothing after it runs, **not even your controller**.

```csharp
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/admin")
        && context.Request.Headers["X-Api-Key"] != "secret")
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsync("No API key.");
        return;                             // next() is NOT called
    }
    await next(context);
});
```

```mermaid
flowchart LR
    R["GET /admin<br/>no key"] --> L["1 Logger"]
    L --> T["2 Timer"]
    T --> K{"3 ApiKey<br/>key ok?"}
    K -->|"no"| X["401<br/>short-circuit"]
    K -->|"yes"| E["Endpoint"]
    X -->|"back out"| T2["2 Timer out"]
    T2 --> L2["1 Logger out"]
```

The demo's output for `GET /admin` without the header: there's **no endpoint line**, and middleware 3 has no "out" line because it never called `next`:

```text
=== GET /admin ===
→ 1 Logger     in
→ 2 Timer      in
→ 3 ApiKey     in
  ❌ 3 ApiKey   no key → 401, short-circuit (endpoint never runs)
← 2 Timer      out  (took 6 ms)
← 1 Logger     out  status 401
```

This is exactly how the real **Authorization** middleware works: no valid token → **401** before your controller runs.

### 4.4 `Use`, `Run` and `Map`

| Method | What it does | Calls `next`? |
|---|---|---|
| `app.Use(...)` | Adds a middleware that **can** pass the request on | Usually yes |
| `app.Run(...)` (with a delegate) | Adds a **terminal** middleware: the end of the line | Never |
| `app.Map("/path", branch => ...)` | Sends requests whose path starts with `/path` down a **separate branch** | — |
| `app.MapGet/MapControllers` | Adds **endpoints**: the code that finally answers | — |

```mermaid
flowchart TD
    IN["request"] --> M1["Use: Logger"]
    M1 --> M2["Use: Timer"]
    M2 --> M3["Use: ApiKey"]
    M3 --> Q{"path starts<br/>with /health?"}
    Q -->|"yes: Map"| H["Run: #quot;Healthy#quot;<br/>terminal"]
    Q -->|"no"| EP{"endpoint<br/>matches?"}
    EP -->|"yes"| OK["MapGet: 200"]
    EP -->|"no"| NF["404"]
```

> ℹ️ `app.Run()` with **no arguments** at the end of `Program.cs` is a different thing: it starts the server.

### 4.5 Order matters

The order of `app.UseXxx()` lines **is** the order of execution. Get it wrong and nothing throws; it just **silently behaves wrong**.

```mermaid
flowchart LR
    subgraph RIGHT["✅ Right order"]
        direction TB
        R1["UseAuthentication<br/>who are you?"] --> R2["UseAuthorization<br/>are you allowed?"]
        R2 --> R3["MapControllers"]
    end
    subgraph WRONG["❌ Wrong order"]
        direction TB
        W1["UseAuthorization<br/>are you allowed?"] --> W2["UseAuthentication<br/>who are you?"]
        W2 --> W3["MapControllers"]
    end
    RIGHT ~~~ WRONG
```

In the wrong order, Authorization runs **before** the app knows who the user is, so every protected request fails with 401.

The order Microsoft recommends (you'll add most of these in later sessions):

```mermaid
flowchart TD
    A["Exception handler<br/>Session 10"] --> B["HSTS"]
    B --> C["HttpsRedirection"]
    C --> D["Static files"]
    D --> E["Routing"]
    E --> F["CORS<br/>Session 21"]
    F --> G["Authentication"]
    G --> H["Authorization"]
    H --> I["Your custom middleware"]
    I --> J["Endpoints<br/>MapControllers"]
```

> ⚠️ **Correction:** the deck's pipeline picture shows **HTTPS → Authorization → Routing → Controller**. In a real app **routing comes before authorization**: Authorization has to know **which endpoint** was chosen to read its `[Authorize]` rules. With `WebApplication` (the minimal hosting model) you usually don't write `UseRouting()` at all: it's **added for you near the start of the pipeline**, and `MapControllers()` endpoints run at the end.

What the template's pipeline really looks like when it runs (in Development):

```mermaid
flowchart LR
    REQ["request"] --> DEP["Developer<br/>exception page<br/>(added for you)"]
    DEP --> RT["Routing<br/>(added for you)"]
    RT --> HR["UseHttpsRedirection"]
    HR --> AZ["UseAuthorization"]
    AZ --> EP["MapControllers<br/>endpoint"]
```

- You'll write your **own middleware classes** in **Session 10** (global error handling) and **Session 21** (rate limiting, CORS).

---

## 5. Layered Architecture

> ▶ **Run it:** `Session08.TaskManagerApi` in [`Demo`](Demo/Session08.TaskManagerApi/Program.cs) — look at the `Controllers`, `Services`, `Repositories` and `Models` folders.

### 5.1 Controllers → Services → Repositories

Every project in this course uses **three layers**. Each has **one job**:

| Layer | Job | Knows about | Never does |
|---|---|---|---|
| **Controller** | **Receive**: HTTP in, HTTP out. Read the request, call a service, return a status code. | HTTP, the service interface | Business rules, data access |
| **Service** | **Decide**: all the business logic | The repository interface | Anything about HTTP or SQL |
| **Repository** | **Query**: read and write data, return entities | The data store | Business rules |

```mermaid
flowchart TD
    C["Controllers<br/>RECEIVE<br/>HTTP in / out"] -->|"calls"| S["Services<br/>DECIDE<br/>business logic"]
    S -->|"calls"| R["Repositories<br/>QUERY<br/>data access"]
    R -->|"reads/writes"| D[("Data<br/>List now, database<br/>in Session 14")]
```

> **Rule of thumb** (from the deck): if you can say what a class does in one sentence using only **one** of the words **receive**, **decide**, or **query**, it's in the right layer.

**React analogy** (from the deck): controllers are like your **components**, services like your **hooks**, repositories like your **API call** functions.

### 5.2 One request through the layers

What happens for `GET /api/tasks/2` in the demo:

```mermaid
flowchart LR
    CL["Client<br/>GET /api/tasks/2"] --> KS["Kestrel<br/>web server"]
    KS --> MW["Middleware<br/>pipeline"]
    MW --> RT["Routing<br/>picks GetById"]
    RT --> CT["TasksController<br/>GetById(2)"]
    CT --> SV["TaskService<br/>GetById(2)"]
    SV --> RP["TaskRepository<br/>GetById(2)"]
    RP -->|"TaskItem or null"| SV
    SV --> CT
    CT -->|"200 or 404"| CL
```

| Step | Code | Layer |
|---|---|---|
| Read `id` from the URL | `GetById(int id)` | Controller |
| Ask for the task | `_taskService.GetById(id)` | Controller → Service |
| Any rules? (none for a read) | `_repository.GetById(id)` | Service → Repository |
| Find it in the list | `_tasks.FirstOrDefault(t => t.Id == id)` | Repository |
| Turn the result into HTTP | `task is null ? NotFound() : Ok(task)` | Controller |

### 5.3 Why separate the layers?

| Reason | What it means |
|---|---|
| **Testability** | You can unit-test `TaskService` with no web server and no database (Session 22). |
| **Replaceability** | Swap the database (SQL Server → PostgreSQL) by rewriting **only** the repository. The service never changes. |
| **Readability** | A 20-line controller that only delegates is easy to read. One with SQL buried in it isn't. |
| **Team scaling** | Different people can own different layers without stepping on each other. |

```mermaid
flowchart LR
    subgraph BAD["❌ All in one"]
        direction TB
        B1["TasksController<br/>HTTP + rules + SQL"] --> B2[("Database")]
    end
    subgraph GOOD["✅ Layers"]
        direction TB
        G1["TasksController<br/>HTTP only"] --> G2["TaskService<br/>rules only"]
        G2 --> G3["TaskRepository<br/>SQL only"]
        G3 --> G4[("Database")]
    end
    BAD ~~~ GOOD
```

### 5.4 Adopt this folder structure now

```text
TaskManagerApi.Api/
├── Controllers/            # HTTP layer: one file per resource (TasksController.cs)
├── Services/
│   ├── Interfaces/         # ITaskService.cs
│   └── TaskService.cs
├── Repositories/
│   ├── Interfaces/         # ITaskRepository.cs
│   └── TaskRepository.cs
├── Models/
│   ├── Entities/           # TaskItem.cs: the database model
│   └── DTOs/               # request/response shapes (used from Session 16)
└── Program.cs
```

```mermaid
flowchart TD
    ROOT["TaskManagerApi.Api"] --> CT["Controllers/"]
    ROOT --> SV["Services/"]
    ROOT --> RP["Repositories/"]
    ROOT --> MD["Models/"]
    SV --> SVI["Interfaces/<br/>ITaskService"]
    RP --> RPI["Interfaces/<br/>ITaskRepository"]
    MD --> EN["Entities/<br/>TaskItem"]
    MD --> DT["DTOs/<br/>empty until Session 16"]
```

- Create the **`DTOs`** folder now even though it stays empty until Session 16. Git doesn't store empty folders, so the demo puts a small `README.md` in it.
- **Namespaces follow folders**: `TaskManagerApi.Api.Services.Interfaces`, like the feature folders from [Session 06 §2.2](../Session06/dotnet-backend-session-06-notes.md#22-folders-by-feature-and-the-i-prefix).

---

## 6. Dependency Injection

> ▶ **Run it:** `Session08.DependencyInjection` in [`Demo`](Demo/Session08.DependencyInjection/Program.cs) — `dotnet run --project Session08.DependencyInjection` (a console app that uses the **same container** as ASP.NET Core, so you can see everything without HTTP).

### 6.1 The problem without DI

```csharp
public class TightTaskService
{
    private readonly TaskRepository _repository = new TaskRepository();   // ❌ creates its own dependency
}
```

The class **creates its own dependency** with `new`. That makes it:

- **Tightly coupled:** it's welded to `TaskRepository`, one concrete class.
- **Impossible to swap:** using a different repository means editing this class.
- **Impossible to test alone:** a test of the service always hits the real repository (and later, the real database).

### 6.2 DI: ask, don't create

**Dependency injection** turns this around: a class **declares what it needs** as constructor parameters, and a **container** creates and passes them in. The class **never calls `new`** on its dependencies.

```csharp
public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)    // "I need an ITaskRepository"
    {
        _repository = repository;
    }
}
```

```mermaid
flowchart LR
    subgraph NODI["❌ Without DI"]
        direction TB
        N1["TasksController"] -->|"new"| N2["TaskService"]
        N2 -->|"new"| N3["TaskRepository"]
    end
    subgraph WITHDI["✅ With DI"]
        direction TB
        CN["DI container"] -->|"injects"| W1["TasksController"]
        CN -->|"injects"| W2["TaskService"]
        CN -->|"injects"| W3["TaskRepository"]
    end
    NODI ~~~ WITHDI
```

| Term | Meaning | In the demo |
|---|---|---|
| **Dependency** | An object another object needs to do its job | `TaskService` needs an `ITaskRepository` |
| **Container** | The object that creates dependencies and passes them in | `IServiceCollection` → `ServiceProvider` |
| **Register** | Tell the container "for this interface, use this class" | `AddScoped<ITaskRepository, TaskRepository>()` |
| **Resolve** | Ask the container for an object (it builds the whole chain) | `GetRequiredService<TasksController>()` |
| **Lifetime** | How long the container keeps an object | Singleton, Scoped, Transient (§6.4) |

**The container resolves the whole chain for you.** You ask for a `TasksController`; it sees the constructor needs `ITaskService`, which needs `ITaskRepository`, and builds them from the bottom up:

```mermaid
flowchart TD
    ASK["Request needs<br/>TasksController"] --> C1{"constructor needs?"}
    C1 -->|"ITaskService"| L1["registered → TaskService"]
    L1 --> C2{"constructor needs?"}
    C2 -->|"ITaskRepository"| L2["registered → TaskRepository"]
    L2 --> C3{"constructor needs?"}
    C3 -->|"nothing"| B1["Step 1: new TaskRepository()"]
    B1 --> B2["Step 2: new TaskService(repo)"]
    B2 --> B3["Step 3: new TasksController(service)"]
```

Demo output:

```text
--- 6.2 With DI: the container builds the chain ---
resolved                   = TasksController → TaskService → TaskRepository
controller.GetAll()        = Learn DI, Build the API
```

### 6.3 Why interfaces?

The controller depends on **`ITaskService`**, not `TaskService`. So you can **substitute** another implementation (a test double, a cached version, a different database) **by changing one registration line**, without touching the classes that use it. This is "programming to the interface" from [Session 06 §5.4](../Session06/dotnet-backend-session-06-notes.md#54-programming-to-the-interface).

```csharp
services.AddScoped<ITaskRepository, FakeTaskRepository>();   // ← the only change
```

```text
--- 6.3 Swap the repository: one registration changes ---
resolved                   = TasksController → TaskService → FakeTaskRepository
controller.GetAll()        = FAKE task for a unit test
```

```mermaid
flowchart LR
    CT["TasksController"] --> I["ITaskService"]
    I -.->|"today"| A["TaskService"]
    A --> IR["ITaskRepository"]
    IR -.->|"in the app"| R1["TaskRepository<br/>List / database"]
    IR -.->|"in a test"| R2["FakeTaskRepository<br/>fixed data"]
```

### 6.4 Service lifetimes

**How long does the container keep an instance alive?**

| Lifetime | Register with | One instance per… | Use it for |
|---|---|---|---|
| **Scoped** ⭐ *your default* | `AddScoped` | **HTTP request**: created when needed, disposed when the request ends | Services and repositories |
| **Singleton** | `AddSingleton` | **Whole app**, from first use until shutdown | Stateless helpers: a cache wrapper, a logger adapter. **Must be thread-safe** (many requests use it at once). |
| **Transient** | `AddTransient` | **Every time** it's asked for | Rarely needed: very lightweight, stateless helpers |

The demo resolves each service **twice per request**, for **two requests**. `#1`, `#2`… is the instance number:

```text
            Singleton   Scoped   Transient
request 1   #1 #1       #1 #1    #1 #2
request 2   #1 #1       #2 #2    #3 #4
```

```mermaid
flowchart LR
    subgraph REQ1["Request 1"]
        direction TB
        S1["Singleton #1"] ~~~ SC1["Scoped #1<br/>shared in request 1"]
        SC1 ~~~ T1["Transient #1"]
        T1 ~~~ T2["Transient #2"]
    end
    subgraph REQ2["Request 2"]
        direction TB
        S2["Singleton #1<br/>same object"] ~~~ SC2["Scoped #2<br/>new request, new object"]
        SC2 ~~~ T3["Transient #3"]
        T3 ~~~ T4["Transient #4"]
    end
    REQ1 ~~~ REQ2
```

- **Singleton:** the same `#1` everywhere, forever.
- **Scoped:** the same object **inside one request**, a new one for the next request.
- **Transient:** a new object **every single time**, even twice in the same request.

> ⚠️ **Watch out:** a **Scoped** repository is a **new object on every request**. If it stores tasks in a normal field (`private readonly List<TaskItem> _tasks = new();`), every request gets a **new, empty list**, and the task you POSTed is gone on the next GET. The demo's `TaskRepository` makes the list **`static`** so it's shared. This in-memory list is replaced by a database in Session 14. (`Session08.CommonMistakes` shows both.)

### 6.5 The captive dependency trap

**Never inject a shorter-lived service into a longer-lived one**, for example a **Scoped** service into a **Singleton**. The Singleton lives forever, so it **holds on to ("captures")** the first Scoped object it got, and that object now lives forever too.

```mermaid
flowchart LR
    subgraph OK["✅ Allowed"]
        direction TB
        O1["Scoped"] -->|"uses"| O2["Singleton"]
        O3["Transient"] -->|"uses"| O4["Scoped"]
    end
    subgraph TRAP["❌ Captive dependency"]
        direction TB
        X1["Singleton<br/>lives forever"] -->|"uses"| X2["Scoped<br/>should die after 1 request"]
        X2 --> X3["now lives forever<br/>shared by ALL requests"]
    end
    OK ~~~ TRAP
```

What really happens (from the demo):

```text
❌ request 1: cache #1 holds cart #3   (should be a new cart per request)
❌ request 2: cache #1 holds cart #3   (should be a new cart per request)
✅ validation on: ... Cannot consume scoped service 'ScopedCart' from singleton 'CaptiveCache'.
```

> ⚠️ **Correction:** the deck says *"the container will warn you at startup"*. It's not a warning, and it depends on the environment. We ran it both ways:
>
> | Environment | What happens |
> |---|---|
> | **Development** | ASP.NET Core turns on **scope validation**, so the app **crashes at startup**: `System.AggregateException: Some services are not able to be constructed (... Cannot consume scoped service 'IScopedThing' from singleton 'SingletonThing'.)` |
> | **Production** | **No error at all.** The app starts, and the Scoped service silently lives forever. |
>
> So: always run in **Development** while coding, and never ignore that startup error.

Allowed directions, longest life on top:

```mermaid
flowchart TD
    SG["Singleton<br/>can use: Singleton"] --> SC["Scoped<br/>can use: Singleton, Scoped"]
    SC --> TR["Transient<br/>can use: anything"]
```

### 6.6 Registering services in `Program.cs`

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

var app = builder.Build();
// ... pipeline below
```

- The pattern is always **`AddScoped<IInterface, ConcreteClass>()`**. Callers only ever see the interface.
- **The order of registrations doesn't matter**: `ITaskService` can be registered before `ITaskRepository`. The container builds the chain when it's needed.
- **Register before `builder.Build()`.** After that the container is sealed. We tried it:

```text
❌ after Build(): InvalidOperationException: The service collection cannot be modified because it is read-only.
```

```mermaid
flowchart LR
    A["builder.Services<br/>open: Add… allowed"] -->|"builder.Build()"| B["app.Services<br/>sealed: read-only"]
    B -->|"Add… after Build"| X["❌ InvalidOperationException"]
```

### 6.7 Constructor injection

```csharp
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }
}
```

- Declare the dependency as a **`private readonly` field** typed to the **interface**.
- Take it as a **constructor parameter**. ASP.NET Core creates a **new controller for every request** and asks the container for its constructor parameters.
- The controller **never calls `new TaskService()`**. It doesn't even know the concrete class exists.

> 🆕 **Primary constructors (C# 12+)** give you the same thing in one line. The parameter is available everywhere in the class:
> ```csharp
> public class TasksController(ITaskService taskService) : ControllerBase
> {
>     [HttpGet]
>     public IActionResult GetAll() => Ok(taskService.GetAll());
> }
> ```
> The deck's style (a `readonly` field) is still very common and makes the field read-only, which a primary-constructor parameter isn't. Use whichever the instructor prefers.

**Forget to register something** and you find out on the first request that needs it:

```text
Unable to resolve service for type 'ITaskService' while attempting to activate 'TasksController'.
```

---

## 7. Your First Controller

> ▶ **Run it:** `Session08.TaskManagerApi` in [`Demo`](Demo/Session08.TaskManagerApi/Controllers/TasksController.cs) — `dotnet run --project Session08.TaskManagerApi`, then send the requests in `Session08.TaskManagerApi.http`.

### 7.1 Controller and route attributes

```csharp
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    [HttpGet]                     // GET /api/tasks
    public IActionResult GetAll() { ... }

    [HttpGet("{id}")]             // GET /api/tasks/42
    public IActionResult GetById(int id) { ... }

    [HttpPost]                    // POST /api/tasks
    public IActionResult Create([FromBody] TaskItem task) { ... }
}
```

| Piece | What it does |
|---|---|
| `: ControllerBase` | Gives you `Ok()`, `NotFound()`, `CreatedAtAction()`… (`Controller` is the version with Razor views; APIs use `ControllerBase`) |
| `[ApiController]` | Turns on API behaviours: **automatic 400** for bad input, `[FromBody]` inferred for complex types, Problem Details error bodies. **Requires attribute routing.** |
| `[Route("api/[controller]")]` | The base URL. `[controller]` = the class name **minus `Controller`** → `Tasks` |
| `[HttpGet]`, `[HttpPost]` | Bind an action to an HTTP method |
| `"{id}"` | A **route parameter**: the URL segment goes into the `int id` parameter **by name** |
| `[FromBody]` | Read the parameter from the JSON body. With `[ApiController]` you can leave it out for classes. |

**How a URL becomes a method call:**

```mermaid
flowchart LR
    U["GET /api/tasks/42"] --> R1["api/[controller]<br/>→ api/Tasks"]
    R1 --> R2["[HttpGet(#quot;{id}#quot;)]<br/>→ api/Tasks/{id}"]
    R2 --> B["id = 42<br/>(text → int)"]
    B --> M["GetById(42)"]
```

- Route matching is **case-insensitive**: `/api/tasks` and `/api/Tasks` are the same.
- `GET /api/tasks/abc`: `abc` isn't an `int`, so `[ApiController]` answers **400** automatically. With a **route constraint** `[HttpGet("{id:int}")]`, `abc` doesn't match the route at all and you get **404**.
- Two actions with the same method and template → `AmbiguousMatchException` on the first request.

> ⚠️ **`[ApiController]` without `[Route]` crashes at startup.** We tried it:
> ```text
> Unhandled exception. System.InvalidOperationException: Action 'Probe.Controllers.NoRouteController.Get (Probe)' does not have an attribute route. Action methods on controllers annotated with ApiControllerAttribute must be attribute routed.
> ```

### 7.2 The `TaskItem` entity

```csharp
// Models/Entities/TaskItem.cs
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**C# objects become JSON automatically.** Property names become **camelCase**:

```json
{"id":2,"title":"Create the Web API","isCompleted":false,"createdAt":"2026-01-06T09:00:00Z"}
```

> ℹ️ The deck says to keep the `static List<TaskItem>` **inside the service** for this session. The demo puts it in the **repository**, so the three layers from §5 each have something to do. Both work; follow the instructor. It's replaced by EF Core and a real database in **Session 14**.

### 7.3 The three endpoints

| Method | URL | Success | Failure |
|---|---|---|---|
| GET | `/api/tasks` | **200 OK** + JSON array | — |
| GET | `/api/tasks/{id}` | **200 OK** + the task | **404 Not Found** |
| POST | `/api/tasks` | **201 Created** + `Location` header + the new task | **400 Bad Request** |

```mermaid
flowchart TD
    R["request"] --> M{"method + URL"}
    M -->|"GET /api/tasks"| A["GetAll()"] --> A1["200 + array"]
    M -->|"GET /api/tasks/{id}"| B["GetById(id)"] --> B1{"found?"}
    B1 -->|"yes"| B2["200 + task"]
    B1 -->|"no"| B3["404"]
    M -->|"POST /api/tasks"| C["Create(task)"] --> C1{"title ok?"}
    C1 -->|"no"| C2["400"]
    C1 -->|"yes"| C3["201 + Location"]
```

### 7.4 Returning the right status code

```csharp
return Ok(tasks);                                                   // 200 OK, body serialised to JSON
return CreatedAtAction(nameof(GetById), new { id = task.Id }, task); // 201 Created + Location header
return NotFound();                                                  // 404 Not Found
return BadRequest();                                                // 400 Bad Request
```

All these helpers live on **`ControllerBase`**, so your controller inherits them.

**`CreatedAtAction`** builds the `Location` header for you from three things:

```mermaid
flowchart LR
    A["nameof(GetById)<br/>which action"] --> L["Location header:<br/>…/api/Tasks/4"]
    B["new { id = 4 }<br/>its route values"] --> L
    C["task<br/>the response body"] --> BODY["201 body:<br/>the new task as JSON"]
```

What the demo really returns for the POST:

```text
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5080/api/Tasks/4

{"id":4,"title":"Write the first controller","isCompleted":false,"createdAt":"2026-12-10T15:58:27.7961071Z"}
```

> ℹ️ The `Location` is a **full URL**, and it says `Tasks` with a capital **T** (from the class name via `[controller]`). The deck writes `/api/tasks/{newId}`. Both point to the same resource, because routing ignores case.

> ⚠️ **Correction:** the deck says `NotFound()` and `BadRequest()` return an **empty body**. With `[ApiController]` they return a **Problem Details** JSON body (`Content-Type: application/problem+json`):
> ```json
> {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-5e4a…-00"}
> ```
> `BadRequest("Title is required.")` with a message sends that message as plain text instead. You'll make all error bodies consistent in **Session 10**.

**Which helper do I return?**

```mermaid
flowchart TD
    Q1{"Did the request<br/>make sense?"} -->|"no"| BR["BadRequest()<br/>400"]
    Q1 -->|"yes"| Q2{"Does the resource<br/>exist?"}
    Q2 -->|"no"| NF["NotFound()<br/>404"]
    Q2 -->|"yes"| Q3{"Did you create<br/>something new?"}
    Q3 -->|"yes"| CR["CreatedAtAction(…)<br/>201"]
    Q3 -->|"no"| OK["Ok(data)<br/>200"]
```

> ⚠️ **If your actions are `async` (Session 07 §8.5):** ASP.NET Core **removes the `Async` suffix** from action names. So `CreatedAtAction(nameof(GetByIdAsync), ...)` looks for an action called `GetByIdAsync` that doesn't exist, and the POST fails **after the item was saved**:
> ```text
> 500 — System.InvalidOperationException: No route matches the supplied values.
> ```
> Name the action `GetById` (even if it's `async`), or add `[ActionName("GetById")]`. See [Session 07 §8.5](../Session07/dotnet-backend-session-07-notes.md#85-preview-an-async-controller-action).

### 7.5 Testing it

Start the API, then send the requests in `Session08.TaskManagerApi.http` (or the same ones in Postman). What we got:

| # | Request | Status | Notes |
|---|---|---|---|
| 1 | `GET /api/tasks` | **200** | 3 seeded tasks |
| 2 | `GET /api/tasks/2` | **200** | `"title":"Create the Web API"` |
| 3 | `GET /api/tasks/99` | **404** | Problem Details body |
| 4 | `POST /api/tasks` `{"title":"Write the first controller"}` | **201** | `Location: http://localhost:5080/api/Tasks/4` |
| 5 | `POST /api/tasks` `{"title":"   "}` | **400** | `Title is required.` (our check) |
| 6 | `POST /api/tasks` with broken JSON | **400** | automatic, from `[ApiController]`: `"One or more validation errors occurred."` |
| 7 | `GET /openapi/v1.json` | **200** | the OpenAPI document (Development only) |

```mermaid
flowchart LR
    E["Postman / .http"] -->|"POST"| API["TaskManagerApi"]
    API -->|"201 + Location"| E
    E -->|"GET Location URL"| API
    API -->|"200 + task"| E
```

---

## 8. Debugging a Web API

| Action | Visual Studio 2026 | VS Code |
|---|---|---|
| Start with the debugger | **F5** (http profile) | **F5** → **C#** → pick the project |
| Stop inside an action | **F9** on a line in `GetById`, then send the request from the `.http` file or Postman | Same |
| See what arrived | Hover `id` or `task`; **Locals** window | **Variables** panel |
| See the whole request | **Watch** `HttpContext.Request.Path`, `HttpContext.Request.Headers` | Same in **Watch** |
| Step into the service | **F11** on `_taskService.GetById(id)` | **F11** |
| See the status and headers | The `.http` response pane, or Postman's **Headers** tab | REST Client response tab |
| Startup crash (DI, routes) | Read the **first** exception in the Output window | Read the **Debug Console** |
| Hot reload while running | **Alt+F10** (or the 🔥 button) | `dotnet watch --project <Project>` |

> **Try it:** put a breakpoint in `TasksController.GetById` and in `TaskService.GetById`. Send `GET /api/tasks/99`. Step with **F10/F11** and watch the `null` travel back up to `return NotFound();`. Then put a breakpoint on `await next(context);` in `Session08.Middleware` and send one request: you hit each middleware twice (in and out).

Docs: [Debug ASP.NET Core apps (VS)](https://learn.microsoft.com/visualstudio/debugger/how-to-enable-debugging-for-aspnet-applications) · [Debugging C# in VS Code](https://code.visualstudio.com/docs/csharp/debugging)

---

## 9. Common Mistakes

> ▶ **Run it:** `Session08.CommonMistakes` in [`Demo`](Demo/Session08.CommonMistakes/Program.cs) — `dotnet run --project Session08.CommonMistakes`

| Mistake | What goes wrong | Do this instead |
|---|---|---|
| `dotnet new webapi` without `--use-controllers` | A Minimal API project: no `Controllers` folder | Add `--use-controllers` |
| Keeping `WeatherForecastController` | Sample code in your real project | Delete it and `WeatherForecast.cs` |
| Copying the deck's Swagger lines | `AddSwaggerGen` doesn't compile without the Swashbuckle package | `AddOpenApi()` / `MapOpenApi()` (already in the template) |
| Forgetting `app.MapControllers()` | **Every request returns 404**, no error | Keep `app.MapControllers();` before `app.Run();` |
| `[ApiController]` with no `[Route]` | App crashes at startup | `[Route("api/[controller]")]` on the class |
| Not registering a service | `Unable to resolve service for type 'ITaskService' while attempting to activate 'TasksController'.` | `builder.Services.AddScoped<ITaskService, TaskService>();` |
| Constructor asks for `TaskService`, you registered `ITaskService` | `Unable to resolve service for type 'TaskService' ...` | Depend on the **interface** |
| `builder.Services.Add…` after `builder.Build()` | `The service collection cannot be modified because it is read-only.` | All registrations above `Build()` |
| A normal (non-static) `List` field in a Scoped repository | Data disappears between requests | `static` list for now; a database from Session 14 |
| Scoped service inside a Singleton | Crash at startup in Development; silent bug in Production | Same or shorter lifetime than the consumer |
| `new TaskService()` inside the controller | Tightly coupled, can't test or swap | Constructor injection |
| Business logic or data queries in the controller | Hard to test and change | Controller → Service → Repository |
| `CreatedAtAction(nameof(GetByIdAsync), …)` | `500 No route matches the supplied values.` | Action named `GetById`, or `[ActionName]` |
| `UseAuthorization()` before `UseAuthentication()` | Every protected request fails with 401 | Authentication first, then Authorization |
| Secrets in `appsettings.Development.json` | It's committed to Git | User Secrets / environment variables |

---

## 10. Summary

- `dotnet new webapi --use-controllers` scaffolds a working project. **`Program.cs`** is the single entry point: **register services**, then `Build()`, then **configure the pipeline**, then `Run()`.
- Every request passes through the **middleware pipeline** in the order you registered it, and the response comes back in **reverse order**. A middleware can **short-circuit** by not calling `next`.
- **Routing** runs before **Authorization**; **Authentication** before **Authorization**. Wrong order fails silently.
- **Controllers** receive, **Services** decide, **Repositories** query. Each layer has one job and can be tested and replaced on its own.
- **Dependency injection**: classes ask for **interfaces** in their constructor; the **container** builds the chain. Swap an implementation by changing **one registration**.
- Use **Scoped** for services and repositories. **Singleton** = one for the app, **Transient** = new every time. Never put a Scoped inside a Singleton (**captive dependency**).
- `Ok()`, `NotFound()`, `BadRequest()` and `CreatedAtAction()` give the right status codes. **POST returns 201 with a `Location` header.**
- `[ApiController]` adds automatic 400s and **Problem Details** error bodies, and requires `[Route]`.
- On .NET 10 the template has **OpenAPI** (`/openapi/v1.json`), **no Swagger UI**. Test with `.http` files or Postman.

---

## 11. Lab: First TasksController

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-08-lab.md`](Lab/dotnet-backend-session-08-lab.md#part-1--in-session-lab-first-taskscontroller) — steps, hints, the Postman checklist. There is **no solution project**: you build it in your own `TaskManagerApi` repository.

Build a `TasksController` with in-memory data (40 minutes on the agenda). No database yet; that arrives in Session 14.

**Acceptance criteria:**

- [ ] A `TaskItem` entity (`Id`, `Title`, `IsCompleted`, `CreatedAt`).
- [ ] `GET /api/tasks` returns all tasks — **200 OK**.
- [ ] `GET /api/tasks/{id}` returns one task — **200 OK**, or **404 Not Found** for a missing id.
- [ ] `POST /api/tasks` creates a task — **201 Created** with `Location: /api/tasks/{newId}`.
- [ ] All three endpoints tested end-to-end in Postman.

```mermaid
flowchart LR
    PM["Postman"] --> CT["TasksController"]
    CT -->|"ITaskService"| SV["TaskService"]
    SV -->|"static List"| DATA[("TaskItem list")]
    CT -->|"status code"| PM
```

---

## 12. Code Review & Discussion

Step back from the code and challenge the decisions before they become habits.

**"What would break if you put database code directly in your controller?"**

<details>
<summary>Think about testing, readability, and changing the query</summary>

- **Testing:** you can't test the controller's logic without a real database running.
- **Readability:** HTTP handling, business rules and SQL end up mixed in one long method.
- **Change:** the same query is copied into several controllers; changing it (or the database) means finding every copy.
- **Reuse:** a background job or another controller that needs the same data can't call it.

</details>

**"Why would you want an interface (`ITaskService`) rather than depending directly on `TaskService`?"**

<details>
<summary>Think about tests, and about a second implementation later</summary>

- **Tests:** register a fake `ITaskService` with fixed data and test the controller alone.
- **A second implementation:** a cached version, or one that calls another API, can replace it by changing **one line** in `Program.cs` (see the swap in §6.3).
- **Clear contract:** the controller only sees what the interface promises, not every public method of the class.

</details>

---

## 13. Assignment: BooksApi

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-08-lab.md`](Lab/dotnet-backend-session-08-lab.md#part-2--take-home-assignment-booksapi) — folder tree, CLI steps, hints, skeletons and a test checklist. No solution code is given.

Create a **new** .NET Web API project called **`BooksApi`** that applies the layered architecture and dependency injection from this session.

**Acceptance criteria:**

- [ ] The project follows the folder structure: `Controllers/`, `Services/Interfaces/`, `Repositories/Interfaces/`, `Models/Entities/`.
- [ ] A `Book` entity with `Id` (int), `Title` (string), `Author` (string), and `Year` (int).
- [ ] An `IBooksService` interface with `GetAll()` and `GetById(int id)`, and a concrete in-memory `BooksService`.
- [ ] A `BooksController` with `GET /api/books` and `GET /api/books/{id}` (**404** if not found).
- [ ] `BooksService` registered as **Scoped** in `Program.cs` and injected into the controller through the constructor.

**Bonus:** add `POST /api/books` that creates a book and returns **201 Created** with a `Location` header pointing to the new resource.

```mermaid
flowchart TD
    REQ["GET /api/books/{id}"] --> BC["BooksController"]
    BC -->|"IBooksService"| BS["BooksService<br/>(Scoped)"]
    BS --> Q{"book found?"}
    Q -->|"yes"| R200["200 + book"]
    Q -->|"no"| R404["404"]
```

---

## 14. Before Next Session

**Next: [Session 09, HTTP Methods & Status Codes](../Session09/dotnet-backend-session-09-notes.md)**

- A full tour of **GET, POST, PUT, PATCH, and DELETE**: when to use each and why.
- The complete **status code** vocabulary: 2xx, 3xx, 4xx, 5xx.
- **Idempotency and safety**: properties that limit how clients and proxies may behave.
- Expanding the `TasksController` with **PUT, PATCH, and DELETE** endpoints.

**To do:**

- [ ] Finish the lab ([§11](#11-lab-first-taskscontroller)): your `TasksController` GET and POST endpoints must pass **all** acceptance criteria before Session 09.
- [ ] Do the assignment ([§13](#13-assignment-booksapi)) and push it to GitHub.
- [ ] Run `Session08.Middleware` and explain to yourself why the "out" lines are in reverse order.
- [ ] Break your own DI on purpose (comment out a registration) and read the error.

**Think about:**

1. In which order do these lines run for one request: two `app.Use(...)` middlewares, then the controller? And on the way back?
2. A middleware returns a response without calling `next`. Does the controller run?
3. You register `TaskRepository` as **Scoped** and keep tasks in a normal `List` field. You POST a task, then GET all. Is it there?
4. Why is it a problem to inject a **Scoped** `ITaskRepository` into a **Singleton** cache?
5. What does `[controller]` become in `[Route("api/[controller]")]` on `BooksController`?
6. Why should POST return **201** and not **200**?

<details>
<summary>Answers</summary>

1. In: middleware 1 → middleware 2 → controller. Out: middleware 2 → middleware 1 (reverse order, §4.2).
2. No. It short-circuited: nothing after it runs (§4.3).
3. No. A Scoped repository is a new object for every request, so each request has a new, empty list. Make the list `static` for now (§6.4).
4. The Singleton lives for the whole app, so it keeps the first repository forever: a captive dependency. In Development the app won't even start (§6.5).
5. `Books`, the class name without `Controller`. The URL is `/api/books` (case doesn't matter).
6. **201 Created** tells the client a new resource exists, and the `Location` header tells it where. With 200 the client has to guess, or do another request to find the new id (§7.4).

</details>

---

## 15. Links

**The project and `Program.cs`**

| Topic | Link |
|---|---|
| Tutorial: create a controller-based Web API | <https://learn.microsoft.com/aspnet/core/tutorials/first-web-api> |
| `dotnet new webapi` options | <https://learn.microsoft.com/dotnet/core/tools/dotnet-new-sdk-templates> |
| `WebApplication` and the minimal hosting model | <https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/webapplication> |
| Configuration (`appsettings`, layering) | <https://learn.microsoft.com/aspnet/core/fundamentals/configuration/> |
| Environments (`ASPNETCORE_ENVIRONMENT`) | <https://learn.microsoft.com/aspnet/core/fundamentals/environments> |
| Safe storage of secrets (User Secrets) | <https://learn.microsoft.com/aspnet/core/security/app-secrets> |
| OpenAPI in ASP.NET Core (.NET 9+) | <https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview> |
| `.http` files in Visual Studio | <https://learn.microsoft.com/aspnet/core/test/http-files> |

**Middleware**

| Topic | Link |
|---|---|
| ASP.NET Core middleware (order, `Use`/`Run`/`Map`) | <https://learn.microsoft.com/aspnet/core/fundamentals/middleware/> |
| Middleware in Minimal API apps (what `WebApplication` adds for you) | <https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/middleware> |
| Write custom middleware | <https://learn.microsoft.com/aspnet/core/fundamentals/middleware/write> |
| Routing | <https://learn.microsoft.com/aspnet/core/fundamentals/routing> |

**Dependency injection**

| Topic | Link |
|---|---|
| Dependency injection in ASP.NET Core | <https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection> |
| Service lifetimes | <https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/service-lifetimes> |
| DI guidelines (captive dependency, thread safety) | <https://learn.microsoft.com/dotnet/core/extensions/dependency-injection-guidelines> |
| Primary constructors | <https://learn.microsoft.com/dotnet/csharp/whats-new/tutorials/primary-constructors> |

**Controllers**

| Topic | Link |
|---|---|
| Create web APIs with controllers (`[ApiController]`) | <https://learn.microsoft.com/aspnet/core/web-api/> |
| Routing to controller actions | <https://learn.microsoft.com/aspnet/core/mvc/controllers/routing> |
| Controller action return types | <https://learn.microsoft.com/aspnet/core/web-api/action-return-types> |
| Handle errors (Problem Details) | <https://learn.microsoft.com/aspnet/core/web-api/handle-errors> |

**Debugging**

| Topic | Link |
|---|---|
| Debug ASP.NET Core (VS) | <https://learn.microsoft.com/visualstudio/debugger/how-to-enable-debugging-for-aspnet-applications> |
| Debugging C# in VS Code | <https://code.visualstudio.com/docs/csharp/debugging> |
| Hot Reload / `dotnet watch` | <https://learn.microsoft.com/aspnet/core/test/hot-reload> |
