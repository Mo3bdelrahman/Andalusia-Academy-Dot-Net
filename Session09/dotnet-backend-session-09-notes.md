# Session 09 — HTTP Methods & Status Codes (Study Notes)

> **Course:** Backend Development with .NET — Andalusia Academy
> **Session:** 09 · Week 2 · 2 hours
> **Source deck:** <https://seifmansour.com/courses/dotnet-backend/9>
> The **contract** between your API and every client. Picking the right **method** and returning the right **status code** is what makes the `TasksController` from Session 08 a real REST API, and it's what Session 10's error handling builds on.

> ℹ️ **These notes use .NET 10 and C# 14.** Everything in the deck works on .NET 10, except where marked ⚠️ **Correction**. Newer things worth knowing are marked 🆕. Every code sample and every HTTP response here was run on the .NET 10 SDK (10.0.405). Extra detail beyond the deck comes from RFC 9110, MDN and Microsoft Learn (see [Links](#14-links)).

> Diagrams are written in **Mermaid**. They render on GitHub, Azure DevOps Wiki, Notion, and in VS Code with the *Markdown Preview Mermaid Support* extension.

> ℹ️ The deck says **Week 2** (the same as Session 08). Check the order with the instructor.

---

## Table of Contents

1. [Session Goals & Agenda](#1-session-goals--agenda)
2. [Before You Start](#2-before-you-start) · [Practice projects](#23-practice-projects-for-this-session)
3. [HTTP Methods](#3-http-methods)
4. [Idempotency & Safety](#4-idempotency--safety)
5. [HTTP Status Codes](#5-http-status-codes)
6. [Wrong Codes in the Wild](#6-wrong-codes-in-the-wild)
7. [Testing Status Codes in Postman](#7-testing-status-codes-in-postman)
8. [Debugging HTTP Problems](#8-debugging-http-problems)
9. [Common Mistakes](#9-common-mistakes)
10. [Summary](#10-summary)
11. [Lab: Fix the Broken API](#11-lab-fix-the-broken-api)
12. [Assignment: ProductsController](#12-assignment-productscontroller)
13. [Before Next Session](#13-before-next-session)
14. [Links](#14-links)

---

## 1. Session Goals & Agenda

By the end of the session you should be able to:

- **Choose the correct HTTP method** for any given operation.
- **Return the correct status code** for every possible outcome.
- Explain **idempotency** and **safety**, and why clients depend on them.
- Identify and fix **common HTTP misuse** found in real-world APIs.
- **Test** every method and status code scenario confidently in Postman.

**The big idea:** a request says **what to do** with its **method**, and the response says **how it went** with its **status code**. Both are read by machines (browsers, proxies, monitoring, HTTP libraries) **before anyone reads the body**.

```mermaid
flowchart LR
    C["Client<br/>method + URL"] -->|"what to do"| S["Your API<br/>status code + body"]
    S -->|"how it went"| C
    S -->|"body<br/>the details"| C
    P["Proxies, CDNs,<br/>monitoring"] -.->|"read the code"| S
```

| Time | Topic | Type | Duration |
|---|---|---|---|
| 0:00 | HTTP methods — the full picture | Theory | 30 min |
| 0:30 | Idempotency & safety explained | Theory | 15 min |
| 0:45 | HTTP status codes — by family | Theory | 25 min |
| 1:10 | Live demo — wrong codes in the wild | Demo | 15 min |
| 1:25 | Lab — fix the broken API | Lab | 25 min |
| 1:50 | Wrap-up | Discussion | 10 min |

---

## 2. Before You Start

### 2.1 Running the demos

The same setup as [Session 08 §2](../Session08/dotnet-backend-session-08-notes.md#2-before-you-start): a Web API **keeps running** until **Ctrl+C**, and you send requests from the project's **`.http` file** or **Postman**.

| Way | How |
|---|---|
| Visual Studio 2026 | Set as startup project → **http** profile → **Ctrl+F5** → open the `.http` file → **Send request** |
| VS Code / terminal | `dotnet run --project Session09.HttpMethods`, then **Send Request** in the `.http` file (REST Client extension) |
| curl | `curl -i -X DELETE http://localhost:5090/api/tasks/4` (`-i` shows the status line) |

### 2.2 Read the status line first

Every response starts with a **status line**. Look at it **before** the body:

```text
HTTP/1.1 201 Created                                  ← version, status code, reason phrase
Content-Type: application/json; charset=utf-8         ← headers
Location: http://localhost:5090/api/Tasks/3

{"id":3,"title":"Fix the broken API",...}             ← body
```

In Postman the code is at the top-right of the response (**201 Created**). In a `.http` file it's the first line of the response tab. A refresher on requests and responses is in [Session 01 §3](../Session01/dotnet-backend-session-01-notes.md#3-the-clientserver-model--http).

### 2.3 Practice projects for this session

Ready-made code is in this `Session09` folder, next to these notes (see [README.md](README.md)):

```text
Session09/
├── Demo/Session09.Demo.slnx                  ← one project per topic
│   ├── Session09.HttpMethods                 §3     Web API (port 5090): GET/POST/PUT/PATCH/DELETE on /api/tasks
│   ├── Session09.Idempotency                 §4     console: what a retry does to POST, PUT, DELETE, PATCH
│   ├── Session09.StatusCodes                 §5     Web API (port 5091): one endpoint per status code
│   └── Session09.CommonMistakes              §6 §9  Web API (port 5092): /api/wrong/… next to /api/right/…
└── Lab/dotnet-backend-session-09-lab.md      ← lab + assignment walkthrough (no solution code)
```

| | Visual Studio 2026 | VS Code |
|---|---|---|
| Open | **File → Open → Project/Solution** → `Demo\Session09.Demo.slnx` | `code Session09` |
| Pick a demo | Right-click the project → **Set as Startup Project** | In the `Demo` folder: `dotnet run --project Session09.HttpMethods` |
| Run | `Ctrl+F5` | the command above, or `F5` → **C#** to debug |
| Send requests | The project's `.http` file → **Send request** | Same, with the REST Client extension |

> ℹ️ **No Lab solution this time.** The lab and the assignment are described step by step in [`Lab/dotnet-backend-session-09-lab.md`](Lab/dotnet-backend-session-09-lab.md).

---

## 3. HTTP Methods

> ▶ **Run it:** `Session09.HttpMethods` in [`Demo`](Demo/Session09.HttpMethods/Controllers/TasksController.cs) — `dotnet run --project Session09.HttpMethods`, then send the requests in `Session09.HttpMethods.http` **from top to bottom**.

**Picking a method isn't style.** It's a **contract** between your API and every client, browser, proxy and CDN that talks to it.

### 3.1 The five core methods

| Method | Use case | Request body? | Idempotent? | Safe? | Typical success |
|---|---|---|---|---|---|
| **GET** | Retrieve a resource | No | Yes | Yes | 200 |
| **POST** | Create a new resource | Yes | No | No | 201 |
| **PUT** | **Replace** a resource entirely | Yes | Yes | No | 200 (or 204) |
| **PATCH** | **Partially** update a resource | Yes | No* | No | 200 (or 204) |
| **DELETE** | Remove a resource | No | Yes | No | 204 |

\* PATCH **can** be idempotent, but HTTP doesn't promise it (§4.2).

**Safe** = no side effects on the server. **Idempotent** = sending it many times has the same effect as sending it once. Both are explained in §4.

With REST ([Session 01 §6](../Session01/dotnet-backend-session-01-notes.md#6-what-is-rest)), **the URL names the thing** and **the method says what to do** with it:

```mermaid
flowchart LR
    U1["/api/tasks<br/>the collection"] --> G1["GET: list all"]
    U1 --> P1["POST: add one"]
    U2["/api/tasks/2<br/>one task"] --> G2["GET: read it"]
    U2 --> PU["PUT: replace it"]
    U2 --> PA["PATCH: change part"]
    U2 --> D["DELETE: remove it"]
```

The demo's controller has exactly these six actions:

```csharp
[HttpGet]                  public IActionResult GetAll([FromQuery] bool? isCompleted) { ... }   // 200
[HttpGet("{id:int}")]      public IActionResult GetById(int id) { ... }                        // 200 / 404
[HttpPost]                 public IActionResult Create(TaskItem task) { ... }                  // 201 / 400
[HttpPut("{id:int}")]      public IActionResult Replace(int id, TaskItem task) { ... }         // 200 / 404 / 400
[HttpPatch("{id:int}")]    public IActionResult Update(int id, TaskPatch patch) { ... }        // 200 / 404 / 400
[HttpDelete("{id:int}")]   public IActionResult Delete(int id) { ... }                         // 204 / 404
```

### 3.2 Which method to use?

**Ask what the operation does, not what it sounds like.** "Complete a task" sounds like an action, but it really **changes one field** of a task → PATCH.

```mermaid
flowchart TD
    Q1{"Does it change<br/>anything on the server?"} -->|"no, just reading"| GET["GET"]
    Q1 -->|"yes"| Q2{"Does it create<br/>a NEW resource?"}
    Q2 -->|"yes"| POST["POST<br/>server picks the id"]
    Q2 -->|"no"| Q3{"Does it remove<br/>the resource?"}
    Q3 -->|"yes"| DEL["DELETE"]
    Q3 -->|"no"| Q4{"Client sends the<br/>WHOLE object?"}
    Q4 -->|"yes"| PUT["PUT"]
    Q4 -->|"no, some fields"| PATCH["PATCH"]
```

| Operation | Method + URL |
|---|---|
| List open tasks | `GET /api/tasks?isCompleted=false` |
| Read task 5 | `GET /api/tasks/5` |
| Add a task | `POST /api/tasks` |
| Replace task 5 completely | `PUT /api/tasks/5` |
| Mark task 5 as done | `PATCH /api/tasks/5` with `{"isCompleted": true}` |
| Delete task 5 | `DELETE /api/tasks/5` |

### 3.3 Filters go in the query string, not a GET body

```text
GET /api/tasks?isCompleted=false                       ✅ query string
GET /api/tasks   with body {"isCompleted": false}      ❌ body on GET
```

- A body on GET has **no defined meaning** in the HTTP standard (RFC 9110). Many clients, proxies and caches drop it or reject it. `fetch()` in the browser throws an error if you give a GET a body.
- In ASP.NET Core, read query values with **`[FromQuery]`**: `GetAll([FromQuery] bool? isCompleted)`. The demo's `GET /api/tasks?isCompleted=false` returns only task 2.

> ℹ️ For very large or complex searches that don't fit in a URL, the IETF is working on a new **`QUERY`** method (safe, idempotent, **with** a body). It's still a draft, so it isn't supported by ASP.NET Core attributes yet. Today, a `POST /api/tasks/search` is the usual workaround.

### 3.4 PUT vs PATCH

**PUT replaces the whole resource** with what you send. **PATCH changes only the fields you send.**

```csharp
// PUT: copy EVERY field from the request
existing.Title = task.Title;
existing.Description = task.Description;
existing.IsCompleted = task.IsCompleted;

// PATCH: copy only the fields that were sent (null = not sent)
if (patch.Title is not null) existing.Title = patch.Title;
if (patch.Description is not null) existing.Description = patch.Description;
if (patch.IsCompleted is not null) existing.IsCompleted = patch.IsCompleted.Value;
```

The PATCH body class makes every field **nullable**, so "not sent" (`null`) is different from "sent as `false`":

```csharp
public class TaskPatch
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public bool? IsCompleted { get; set; }
}
```

**The PUT trap**, from the demo. Task 2 starts as `{"title":"Learn status codes","description":"By family","isCompleted":true}`. Then:

```mermaid
flowchart LR
    subgraph PUTX["PUT { title } only"]
        direction TB
        A1["title: Learn status codes<br/>description: By family<br/>isCompleted: true"] -->|"PUT"| A2["title: Only the title<br/>description: #quot;#quot; ❌<br/>isCompleted: false ❌"]
    end
    subgraph PATCHX["PATCH { isCompleted } only"]
        direction TB
        B1["title: Learn HTTP methods<br/>description: GET, POST…<br/>isCompleted: true"] -->|"PATCH"| B2["title: unchanged ✅<br/>description: unchanged ✅<br/>isCompleted: false"]
    end
    PUTX ~~~ PATCHX
```

```text
PUT /api/tasks/2   {"title":"Only the title"}
→ 200 {"id":2,"title":"Only the title","description":"","isCompleted":false}

PATCH /api/tasks/1  {"isCompleted":false}
→ 200 {"id":1,"title":"Learn HTTP methods","description":"GET, POST, PUT, PATCH, DELETE","isCompleted":false}
```

- With PUT, the fields you **didn't send** got their **default values** (`""` and `false`). That's correct PUT behaviour; using PUT for a partial update is the bug.
- Rule: **PUT = full representation. PATCH = just the changes.**

> 🆕 There are two standard PATCH body formats: **JSON Merge Patch** (RFC 7396, like the demo: send the fields to change) and **JSON Patch** (RFC 6902, a list of operations like `{"op":"replace","path":"/title","value":"…"}`). ASP.NET Core supports JSON Patch with the `Microsoft.AspNetCore.JsonPatch.SystemTextJson` package. A simple "nullable fields" class is enough for this course.

### 3.5 Common method mistakes

| Mistake | Example | Do this instead |
|---|---|---|
| **The RPC trap**: POST for everything, a verb in the URL | `POST /tasks/complete/5` | `PATCH /tasks/5` with `{"isCompleted": true}` |
| **GET with a body** for filters | `GET /tasks` + `{"status":"open"}` | `GET /tasks?status=open` |
| **PUT for a partial update** | `PUT /tasks/5` with only `{"title":"…"}` | Send the whole object, or use PATCH |
| **PUT that creates a second copy on retry** | PUT handler always inserts | PUT on an existing id **replaces**; if it creates, use the **id from the URL** so a retry finds it |
| **GET that changes data** | `GET /tasks/complete/5` sets `IsCompleted` | Never; crawlers, prefetching and caches call GETs freely |

```mermaid
flowchart LR
    subgraph RPC["❌ RPC style"]
        direction TB
        R1["POST /tasks/create"]
        R2["POST /tasks/complete/5"]
        R3["POST /tasks/delete/5"]
        R1 ~~~ R2 ~~~ R3
    end
    subgraph REST["✅ REST style"]
        direction TB
        S1["POST /tasks"]
        S2["PATCH /tasks/5"]
        S3["DELETE /tasks/5"]
        S1 ~~~ S2 ~~~ S3
    end
    RPC ~~~ REST
```

### 3.6 Two more methods, and 405

| Method | Purpose | Safe | Idempotent |
|---|---|---|---|
| **HEAD** | Like GET, but **headers only, no body** (e.g. "does it exist? how big is it?") | Yes | Yes |
| **OPTIONS** | "Which methods does this URL allow?" Browsers send it for **CORS** pre-flight checks (Session 21) | Yes | Yes |

If a URL exists but not for that method, ASP.NET Core answers **405 Method Not Allowed** by itself. In the demo, `DELETE /api/tasks` (the whole collection) → **405**, because only `GET` and `POST` are defined for `/api/tasks`.

---

## 4. Idempotency & Safety

> ▶ **Run it:** `Session09.Idempotency` in [`Demo`](Demo/Session09.Idempotency/Program.cs) — `dotnet run --project Session09.Idempotency`

**Networks fail. Clients retry.** Whether a retry is harmless or **silently creates duplicate data** depends on the method you chose.

### 4.1 Safe

**Safe** = the request has **no side effects** on the server: calling it once or a hundred times leaves the data unchanged. **GET, HEAD and OPTIONS** are safe (and TRACE, which you won't use).

```text
--- 4.1 GET is safe ---
state before 3× GET   = 1:Learn HTTP
state after  3× GET   = 1:Learn HTTP   ✅ unchanged
```

- "Safe" is about **what the client asked for**. A server may still write a log line or count visits; the **resource** doesn't change.
- That's why browsers, search-engine crawlers and link previews **call GET URLs freely**. A GET that deletes or completes something will be triggered by accident.

### 4.2 Idempotent

**Idempotent** = sending the **same request** many times has the **same effect on the server** as sending it once. **GET, HEAD, OPTIONS, PUT and DELETE** are idempotent.

**Safe implies idempotent. Idempotent doesn't imply safe.** DELETE is idempotent but not safe: the first call changed the server.

```mermaid
flowchart LR
    subgraph IDEM["Idempotent"]
        direction TB
        subgraph SAFE["Safe"]
            direction TB
            G["GET"] ~~~ H["HEAD"] ~~~ O["OPTIONS"]
        end
        PU["PUT"] ~~~ DE["DELETE"]
    end
    subgraph NOT["Not idempotent"]
        direction TB
        PO["POST"] ~~~ PA["PATCH*"]
    end
    IDEM ~~~ NOT
```

| Method | Safe | Idempotent |
|---|---|---|
| GET | Yes | Yes |
| POST | No | No |
| PUT | No | Yes |
| PATCH | No | No* |
| DELETE | No | Yes |

**Idempotent means the same effect, not the same status code.** Deleting twice:

```text
--- 4.2 DELETE sent twice ---
DELETE → 204, retry → 404
tasks now             = (count 0)   ✅ same state as after one DELETE
```

> ⚠️ **Correction:** the deck says *"DELETE is idempotent (second call still returns success)"* and the summary says *"no exception for an already-deleted resource on a second call"*. The second DELETE usually returns **404 Not Found**, and that's **fine**: the server is in the same state either way. MDN's own example of an idempotent DELETE returns 200 then 404. What matters: **don't throw a 500** on the second call. (Returning 204 again is also allowed; pick one and be consistent.)

```mermaid
flowchart LR
    S0["task 4 exists"] -->|"DELETE 1"| S1["task 4 gone<br/>204"]
    S1 -->|"DELETE 2"| S2["task 4 still gone<br/>404"]
    S2 --> R["same server state<br/>= idempotent ✅"]
```

**Why PATCH isn't promised to be idempotent:** it depends on **what the patch says**.

```text
--- 4.2 PATCH sent twice ---
'set priority to 3' ×2 = 3   ✅ happens to be idempotent
'add 1 to priority' ×2 = 3   ❌ not idempotent (started at 1)
```

### 4.3 Why clients depend on this: the retry problem

The client sends a request. The server **does the work**, but the response **gets lost** (timeout, dropped connection). The client can't tell whether it worked, so it **sends it again**.

```mermaid
flowchart LR
    subgraph POSTR["POST: not idempotent"]
        direction TB
        P1["Client: POST"] --> P2["Server saves #2"]
        P2 -->|"response lost"| P3["Client: retry"]
        P3 --> P4["Server saves #3"]
        P4 --> P5["❌ 2 copies"]
    end
    subgraph PUTR["PUT: idempotent"]
        direction TB
        U1["Client: PUT"] --> U2["Server sets title"]
        U2 -->|"response lost"| U3["Client: retry"]
        U3 --> U4["Server sets title again"]
        U4 --> U5["✅ same state"]
    end
    POSTR ~~~ PUTR
```

```text
--- 4.3 POST sent twice (timeout → retry) ---
POST → 201, retry → 201
tasks now             = 1:Learn HTTP, 2:Buy milk, 3:Buy milk   ❌ 2 copies of 'Buy milk'

--- 4.3 PUT sent twice ---
PUT → 200, retry → 200
tasks now             = 1:Learn HTTP well   ✅ same state as after one PUT
```

The same happens with the demo API: sending the same `POST /api/tasks` twice creates **task 3 and task 4**, while sending the same `PUT /api/tasks/2` twice returns the same task both times.

> ⚠️ **Correction:** the deck says *"HTTP clients (Axios, fetch, .NET HttpClient) automatically retry requests on network timeout — but only if the method is idempotent."* That isn't how these clients behave:
>
> | Client | What it really does |
> |---|---|
> | `fetch()`, plain **Axios**, plain **`HttpClient`** | **No automatic retries** at all |
> | **axios-retry** (an Axios plugin) | By default retries 5xx errors only for **GET, HEAD, OPTIONS, PUT, DELETE** |
> | .NET **`AddStandardResilienceHandler()`** (Microsoft.Extensions.Http.Resilience) | Retries **every** method by default, **POST included**. Call `options.Retry.DisableForUnsafeHttpMethods()` to stop retrying POST, PATCH, PUT, DELETE and CONNECT. |
>
> The deck's point still stands: **whoever adds retries (a library, a proxy, a user clicking twice) relies on idempotency**, and a POST retry creates duplicates.

CDNs, caches and load balancers also use these properties: they **cache** and **replay** safe requests, never POSTs.

### 4.4 🆕 Making POST safe to retry: an Idempotency-Key

Payment APIs (Stripe, for example) solve the POST problem with a header: the client creates **one unique key per operation** and sends the **same key on every retry**. The server remembers keys it has already processed and **doesn't create the resource twice**.

```text
POST /api/payments
Idempotency-Key: 6f1c2a9e-...        ← the same value on the retry
```

```text
--- 4.4 POST + Idempotency-Key ---
POST → 201, retry → 201
tasks now             = 1:Learn HTTP, 2:Buy milk   ✅ only one 'Buy milk'
```

```mermaid
flowchart TD
    R["POST + Idempotency-Key: K"] --> Q{"seen key K<br/>before?"}
    Q -->|"no"| C["create it<br/>remember K"]
    Q -->|"yes"| S["return the first result<br/>create nothing"]
    C --> A["201"]
    S --> A
```

The `Idempotency-Key` header is an IETF **draft**, not yet a final standard. You won't need it in this course; it's good to know when you meet it in real APIs.

---

## 5. HTTP Status Codes

> ▶ **Run it:** `Session09.StatusCodes` in [`Demo`](Demo/Session09.StatusCodes/Controllers/CodesController.cs) — `dotnet run --project Session09.StatusCodes`, then send the requests in `Session09.StatusCodes.http`.

**The three-digit number is a machine-readable signal.** Browsers, monitoring tools, load balancers and frontend frameworks all read it **before** your body is even parsed.

### 5.1 The families

The **first digit** tells you the family:

| Family | Meaning | Who must act |
|---|---|---|
| **1xx** Informational | "Keep going" (rare; handled by the server) | — |
| **2xx** Success | Received, understood, accepted | Nobody: it worked |
| **3xx** Redirection | Further action needed: the resource moved, or use your cached copy | The client follows the redirect |
| **4xx** Client error | **The request is wrong**: bad data, not authenticated, not allowed | **The client** must fix the request |
| **5xx** Server error | **The server failed**, even though the request may be fine | The server; the client can try again later |

```mermaid
flowchart TD
    R["response arrives"] --> Q{"first digit?"}
    Q -->|"2"| S2["✅ 2xx success<br/>use the body"]
    Q -->|"3"| S3["↪ 3xx redirect<br/>follow Location"]
    Q -->|"4"| S4["❌ 4xx client error<br/>fix the request"]
    Q -->|"5"| S5["💥 5xx server error<br/>try again later"]
```

### 5.2 2xx — success

| Code | Name | When to return it | ASP.NET Core |
|---|---|---|---|
| **200** | OK | The default success: GET, PUT, PATCH **with a body** | `Ok(resource)` |
| **201** | Created | A POST that created a resource. **Include a `Location` header** pointing to it | `CreatedAtAction(...)` or `Created(location, resource)` |
| **204** | No Content | Success **with no body**: DELETE, or a PUT/PATCH that returns nothing | `NoContent()` |

```text
POST /api/codes/created   → 201 Created,    Location: /api/codes/items/7
DELETE /api/codes/items/7 → 204 No Content, (empty body)
```

- `Created("/api/codes/items/7", item)` takes the URL **as a string**. `CreatedAtAction(nameof(GetById), new { id }, item)` **builds** it from your routes, so it can't go out of date. Prefer `CreatedAtAction`.

### 5.3 4xx — client errors

| Code | Name | When to return it | ASP.NET Core |
|---|---|---|---|
| **400** | Bad Request | Malformed body, missing required fields, failed validation | `BadRequest()`, or **automatic** with `[ApiController]` |
| **401** | Unauthorized | **No token**, or the token is invalid/expired | `Unauthorized()` |
| **403** | Forbidden | Valid token, but **no permission** for this action | `StatusCode(403)` / `Problem(statusCode: 403)` (see §5.5) |
| **404** | Not Found | The resource doesn't exist: wrong id, deleted record | `NotFound()` |
| **409** | Conflict | Clashes with the current state: duplicate email, two people editing at once | `Conflict()` |
| **422** | Unprocessable Entity | Well-formed, but **breaks a business rule** (closing a task that's already closed) | `UnprocessableEntity()` |
| **429** | Too Many Requests | Rate limit exceeded (Session 21) | rate-limiting middleware |

What the demo returns:

```text
POST  /api/codes/register {"email":"not-an-email","password":"123"} → 400 (automatic: [EmailAddress], [MinLength(8)])
POST  /api/codes/register {"email":"taken@example.com",…}         → 409 {"error":"taken@example.com is already registered"}
GET   /api/codes/me   (no X-User header)                           → 401
GET   /api/codes/items/99                                          → 404
PATCH /api/codes/tasks/2/close   (already closed)                  → 422 {"error":"Task 2 is already closed"}
```

**400 vs 422:** 400 = "I can't even understand/accept this request" (bad JSON, a missing required field, a wrong type). 422 = "I understand it perfectly, but **the rules say no**".

```mermaid
flowchart TD
    Q0{"Can the server<br/>read the request?"} -->|"no"| C400["400 Bad Request<br/>bad JSON, missing field"]
    Q0 -->|"yes"| Q1{"Do we know<br/>who you are?"}
    Q1 -->|"no"| C401["401 Unauthorized<br/>no token or a bad one"]
    Q1 -->|"yes"| Q2{"Are you<br/>allowed?"}
    Q2 -->|"no"| C403["403 Forbidden"]
    Q2 -->|"yes"| Q3{"Does the resource<br/>exist?"}
    Q3 -->|"no"| C404["404 Not Found"]
    Q3 -->|"yes"| Q4{"Clashes with<br/>current state?"}
    Q4 -->|"yes: duplicate"| C409["409 Conflict"]
    Q4 -->|"no"| Q5{"Breaks a<br/>business rule?"}
    Q5 -->|"yes"| C422["422 Unprocessable"]
    Q5 -->|"no"| OK["✅ 2xx"]
```

**Automatic 400 from `[ApiController]`.** Put validation attributes on the request class and ASP.NET Core rejects bad input **before your action runs**:

```csharp
public class RegisterRequest
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
}
```

```json
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Email":["The Email field is not a valid e-mail address."], ...}}
```

Two more 4xx codes ASP.NET Core sends **for you**:

| Code | When | Demo |
|---|---|---|
| **405** Method Not Allowed | The URL exists, but not for this method | `PUT /api/codes/ok` |
| **415** Unsupported Media Type | The body isn't JSON (wrong `Content-Type`) | `POST /api/codes/register` with `Content-Type: text/plain` |

> ℹ️ RFC 9110 (2022) renamed **422** to *"Unprocessable Content"* (it started in the WebDAV standard as *"Unprocessable Entity"*). ASP.NET Core still calls the helper `UnprocessableEntity()`. Same code, same meaning.

### 5.4 3xx and 5xx, briefly

| Code | Name | When |
|---|---|---|
| **301** | Moved Permanently | A URL has changed for good; clients should update their bookmarks. `RedirectPermanent(url)` sends it with a `Location` header. |
| **304** | Not Modified | The client's cached copy is still current (ETag / conditional requests). No body. |
| **500** | Internal Server Error | An **unhandled exception**. Let the framework produce it; **never `return StatusCode(500)` yourself**. |
| **503** | Service Unavailable | Overloaded or down for maintenance. Usually sent by the load balancer, not your code. |

```text
GET /api/codes/old-ok → 301, Location: /api/codes/ok
GET /api/codes/crash  → 500 (the action throws InvalidOperationException)
```

**Who decides which code?**

```mermaid
flowchart LR
    subgraph YOU["Your controller code"]
        direction TB
        Y1["200 201 204"]
        Y2["400 401 403 404<br/>409 422"]
        Y1 ~~~ Y2
    end
    subgraph FW["ASP.NET Core"]
        direction TB
        F1["automatic 400<br/>405 415"]
        F2["500 from an<br/>unhandled exception"]
        F1 ~~~ F2
    end
    subgraph INF["Infrastructure"]
        direction TB
        I1["429 rate limiter"]
        I2["502 503 504<br/>load balancer"]
        I1 ~~~ I2
    end
    YOU ~~~ FW ~~~ INF
```

### 5.5 401 vs 403 — memorise this

> **401 = "I don't know who you are."**
> **403 = "I know exactly who you are — and the answer is no."**

- **401**: no token, or an invalid/expired one. The client should **log in (again)**.
- **403**: the token is fine, but the user lacks the role or permission. Logging in again **won't help**.
- Returning 401 when you mean 403 tells the client to re-authenticate, which can't fix anything.

```mermaid
flowchart TD
    R["DELETE /api/codes/admin/users/5"] --> A{"X-User header?"}
    A -->|"missing"| U["401<br/>who are you?"]
    A -->|"sara"| B{"X-Role = admin?"}
    B -->|"no: user"| F["403<br/>no, sara"]
    B -->|"yes"| OK["204<br/>done"]
```

```text
DELETE /api/codes/admin/users/5                                → 401
DELETE /api/codes/admin/users/5   X-User: sara, X-Role: user   → 403
DELETE /api/codes/admin/users/5   X-User: omar, X-Role: admin  → 204
```

(The demo fakes "logging in" with headers. Real authentication with tokens comes later in the course.)

> ⚠️ **`Forbid()` is not "return 403".** `Forbid()` asks the **authentication system** to produce the 403. With no authentication set up (like now), it **crashes with a 500**:
> ```text
> System.InvalidOperationException: No authenticationScheme was specified, and there was no DefaultForbidScheme found.
> ```
> Until the course adds authentication, return `StatusCode(StatusCodes.Status403Forbidden)` or `Problem(statusCode: 403, title: "…")`. (`Unauthorized()` is fine: it just sets 401.)

> ℹ️ The name **"Unauthorized"** for 401 is a historical mistake: it really means **unauthenticated**. 403 is the real "not authorised".

### 5.6 ASP.NET Core cheat sheet

| Outcome | Return | Status | Body |
|---|---|---|---|
| Read it | `Ok(item)` | 200 | the item as JSON |
| Created it | `CreatedAtAction(nameof(GetById), new { id }, item)` | 201 | the item + `Location` |
| Done, nothing to say | `NoContent()` | 204 | none |
| Bad input | `BadRequest()` / `ValidationProblem()` / automatic | 400 | Problem Details |
| Not logged in | `Unauthorized()` | 401 | Problem Details |
| Not allowed | `StatusCode(403)` / `Problem(statusCode: 403)` | 403 | Problem Details |
| Not there | `NotFound()` | 404 | Problem Details |
| Duplicate | `Conflict()` | 409 | Problem Details (or your object) |
| Rule broken | `UnprocessableEntity()` | 422 | Problem Details (or your object) |

> ⚠️ **`Ok(null)` sends 204, not 200.** ASP.NET Core turns a `null` value into **204 No Content** with an empty body (we checked: `GET /api/wrong/orders/maybe/99` → **204**). So "forgot the 404" doesn't even look like an error in Postman. **Check for `null` and return `NotFound()`.**

---

## 6. Wrong Codes in the Wild

> ▶ **Run it:** `Session09.CommonMistakes` in [`Demo`](Demo/Session09.CommonMistakes/Controllers/WrongController.cs) — `dotnet run --project Session09.CommonMistakes`, then send the requests in `Session09.CommonMistakes.http`. Every ❌ request has a ✅ twin.

Real APIs get this wrong more often than you'd expect. What to look for:

| ❌ Wrong | What breaks | ✅ Right |
|---|---|---|
| **200 with an error body**: `{"error":"order not found"}` | Frontend error handlers never fire; the error is silently ignored | **404** |
| **200 on a failed login**: `{"success":false,"message":"wrong password"}` | Monitoring reports 100% success even during an outage | **401** |
| **200 on a create** | No `Location` header; the UI needs an extra GET to find the new id | **201** + `Location` |
| **401 for a known user** without permission | The client logs the user out and in again, which doesn't help | **403** |

```mermaid
flowchart LR
    A["API returns 200<br/>{#quot;error#quot;: …}"] --> B["fetch: response.ok<br/>is true"]
    A --> C["Monitoring:<br/>no errors"]
    A --> D["Load balancer:<br/>healthy"]
    A --> E["Cache:<br/>may store it"]
    B --> X["❌ the error is<br/>invisible"]
    C --> X
    D --> X
    E --> X
```

What the demo returns (status line only):

| Request | ❌ `/api/wrong/…` | ✅ `/api/right/…` |
|---|---|---|
| `GET orders/99` | **200** `{"error":"order not found"}` | **404** |
| `POST login` (wrong password) | **200** `{"success":false,…}` | **401** |
| `POST orders` | **200**, no `Location` | **201**, `Location: http://localhost:5092/api/right/orders/4` |
| ship order 1 | `POST orders/ship/1` → 200 | `PATCH orders/2` `{"isShipped":true}` → 200 |
| `GET orders/maybe/99` | **204** (`Ok(null)`) | **404** |
| `GET reports` as a non-admin | **401** | **403** |
| `GET secrets` | **500** (`Forbid()` with no auth) | **403** Problem Details |

**Why it matters:** monitoring, alerting, load balancers, browser caching, and every HTTP client library **key off the status code, not the body**. A wrong code silently breaks all of them. **The status code is the signal; the body is the detail.**

---

## 7. Testing Status Codes in Postman

Checking the code by eye works for one request. For a whole collection, let Postman check it for you with a **post-response script** (the **Scripts → Post-response** tab of a request; older versions call it **Tests**):

```javascript
pm.test("Status is 201", () => {
    pm.response.to.have.status(201);
});

pm.test("Has a Location header", () => {
    pm.response.to.have.header("Location");
});
```

```javascript
pm.test("DELETE returns no body", () => {
    pm.response.to.have.status(204);
    pm.expect(pm.response.text()).to.eql("");
});
```

Then run the whole collection with **Run collection**: every request shows ✅ or ❌.

```mermaid
flowchart LR
    C["Collection<br/>TaskManagerApi"] --> R1["GET all<br/>expect 200"]
    C --> R2["POST<br/>expect 201 + Location"]
    C --> R3["GET 999<br/>expect 404"]
    C --> R4["DELETE<br/>expect 204"]
    R1 --> RUN["Run collection"]
    R2 --> RUN
    R3 --> RUN
    R4 --> RUN
    RUN --> REP["✅ / ❌ per test"]
```

- **Chain requests:** after the POST, save the new id: `pm.collectionVariables.set("newId", pm.response.json().id);` and use `{{newId}}` in the next request's URL.
- The `.http` files in the demos are the same idea inside your editor.

---

## 8. Debugging HTTP Problems

| Symptom | Where to look | Visual Studio 2026 | VS Code |
|---|---|---|---|
| Wrong status code | Breakpoint on each `return` in the action | **F9**, send the request, **F10** | Same |
| 405 | The method attribute (`[HttpPut]`…) and the route template | Hover the attribute | Same |
| 404 for a URL you're sure exists | Route template, `{id:int}` constraints, `app.MapControllers()` | — | — |
| 415 | The request's `Content-Type` header | Postman: **Body → raw → JSON** | Same |
| 400 you didn't write | `ModelState` errors in the response body (`errors`) | Read the body | Same |
| Unexpected 500 | The exception in the app's console (Development shows the stack trace in the body too) | **Output** window; turn on **Break when thrown** (Exception Settings, `Ctrl+Alt+E`) | **Debug Console**; tick **All Exceptions** in **Breakpoints** |
| 204 instead of 404 | An `Ok(x)` where `x` is `null` | **Watch** the value before `return` | Same |

> **Try it:** in `Session09.HttpMethods`, put a breakpoint on the `return` in `Delete`. Send the same DELETE twice: watch `_taskService.Delete(id)` return `true` then `false`, and the result change from `NoContent()` to `NotFound()`.

Docs: [Debug ASP.NET Core (VS)](https://learn.microsoft.com/visualstudio/debugger/how-to-enable-debugging-for-aspnet-applications) · [Debugging C# in VS Code](https://code.visualstudio.com/docs/csharp/debugging)

---

## 9. Common Mistakes

> ▶ **Run it:** `Session09.CommonMistakes` in [`Demo`](Demo/Session09.CommonMistakes/Program.cs) — `dotnet run --project Session09.CommonMistakes` (Web API, port 5092) and its `.http` file.

| Mistake | What goes wrong | Do this instead |
|---|---|---|
| A GET that changes data | Crawlers, prefetching and retries change data by accident | PATCH/PUT/POST/DELETE for changes |
| POST for everything, verbs in URLs | Not REST; no retry safety, no caching | Nouns in URLs, the method is the verb |
| Filters in a GET body | Dropped or rejected by clients and proxies | Query string + `[FromQuery]` |
| PUT with only some fields | The missing fields are reset to defaults | Send the whole object, or use PATCH |
| POST returns 200 | No 201, no `Location` | `CreatedAtAction(...)` |
| DELETE returns 200 + the deleted object | Not wrong by the standard, but this course expects 204 | `NoContent()` |
| `Ok(task)` when `task` may be `null` | **204** with an empty body, not 404 | `task is null ? NotFound() : Ok(task)` |
| `First(...)` to find by id | Missing id → `InvalidOperationException` → **500** | `FirstOrDefault(...)` + a null check |
| `return StatusCode(500, "Title required")` | A client mistake reported as a server crash | `BadRequest(...)` (400) |
| 200 with `{"error": …}` | Clients and monitoring think it worked | The right 4xx/5xx code |
| 401 for a logged-in user without permission | The client re-authenticates for nothing | 403 |
| `Forbid()` with no authentication configured | **500** InvalidOperationException | `StatusCode(403)` / `Problem(statusCode: 403)` |
| Throwing on the second DELETE | 500 for a perfectly normal retry | 404 (or 204) |
| A project or namespace called `…StatusCodes` | `StatusCodes.Status403Forbidden` → **CS0234**: your namespace hides ASP.NET's `StatusCodes` class | Write the number, or `Microsoft.AspNetCore.Http.StatusCodes.Status403Forbidden` |

---

## 10. Summary

- **GET never modifies data.** If an operation has a side effect, use another method.
- **POST** creates → **201** with a `Location` header. **PUT** replaces the whole object. **PATCH** changes some fields. **DELETE** → **204**, no body.
- **Safe** = no side effects (GET, HEAD, OPTIONS). **Idempotent** = repeating it has the same **effect** (GET, PUT, DELETE…), even if the status code differs (DELETE: 204 then 404).
- Idempotency is a **contract for retries**: a retried POST creates duplicates, a retried PUT is harmless. 🆕 An `Idempotency-Key` makes POST safe to retry.
- Status families: **2xx** success, **3xx** redirect, **4xx** the client's fault, **5xx** the server's fault.
- **401 = who are you? 403 = I know you, but no.** Never confuse them.
- **Never return 200 with an error in the body.** The status code is the signal; the body is the detail.
- In ASP.NET Core: `Ok`, `CreatedAtAction`, `NoContent`, `BadRequest`, `Unauthorized`, `NotFound`, `Conflict`, `UnprocessableEntity`. Watch out: **`Ok(null)` is 204**, and **`Forbid()` needs authentication**.
- Never `return StatusCode(500)`: let unhandled exceptions become 500 (Session 10 makes that clean).

---

## 11. Lab: Fix the Broken API

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-09-lab.md`](Lab/dotnet-backend-session-09-lab.md#part-1--in-session-lab-fix-the-broken-api) — the broken controller to paste, a test table to find each bug, and hints. There is **no solution project**.

Find and fix the **five bugs** in the provided `TasksController` (25 minutes on the agenda):

| Bug | Symptom |
|---|---|
| 1 | A GET endpoint that modifies data on the server |
| 2 | A POST returning 200 instead of 201 |
| 3 | A DELETE returning 200 with a body instead of 204 |
| 4 | A GET by id that returns `null` instead of 404 |
| 5 | A validation failure returning 500 manually — should be 400 |

```mermaid
flowchart LR
    B["Broken controller"] --> T["Send each request<br/>read the status"]
    T --> F["Find the wrong code"]
    F --> X["Fix it"]
    X --> T
    T -->|"all correct"| D["✅ done"]
```

---

## 12. Assignment: ProductsController

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-09-lab.md`](Lab/dotnet-backend-session-09-lab.md#part-2--take-home-assignment-productscontroller) — design table, skeletons, hints and a Postman checklist. No solution code is given.

Build a **`ProductsController`** with in-memory storage and full HTTP method + status code compliance.

- [ ] `GET /api/products` returns **200** with the full list.
- [ ] `GET /api/products/{id}` returns **200** with the product, or **404** if not found.
- [ ] `POST /api/products` creates the product and returns **201** with the new resource in the body.
- [ ] `PUT /api/products/{id}` replaces the full product and returns **200**, or **404** if it doesn't exist.
- [ ] `DELETE /api/products/{id}` removes the product and returns **204** with no body.

**Acceptance criteria:**

- [ ] No endpoint ever returns 200 when an error occurred.
- [ ] The POST response body includes the newly created product with its assigned id.
- [ ] Test all endpoints in Postman and verify the status code on each response.

**Bonus:** add a **PATCH** endpoint that updates only the `Name` field. Return **400** if `Name` is empty or missing from the request body.

```mermaid
flowchart TD
    R["/api/products"] --> G["GET → 200"]
    R --> P["POST → 201 + body"]
    RI["/api/products/{id}"] --> GI["GET → 200 / 404"]
    RI --> PU["PUT → 200 / 404"]
    RI --> D["DELETE → 204 / 404"]
    RI --> PA["PATCH name → 200 / 400 / 404<br/>bonus"]
```

---

## 13. Before Next Session

**Next: [Session 10, Error Handling & Clean Error Responses](../Session10/dotnet-backend-session-10-notes.md)**

- You know **which status code** to return; Session 10 covers **what the error body should look like**, consistently.
- A **global exception handler** built with ASP.NET Core middleware ([Session 08 §4](../Session08/dotnet-backend-session-08-notes.md#4-the-middleware-pipeline)), so your controllers never need a `try`/`catch`.
- The **Problem Details** standard, the same format as .NET's built-in `ValidationProblemDetails` (the `{"type":…,"title":…,"status":…}` bodies you saw today).

> 🆕 The deck names **RFC 7807** for Problem Details. RFC 7807 was replaced in 2023 by **RFC 9457** (same format, small clarifications). Both names refer to the same `application/problem+json` bodies.

**To do:**

- [ ] Finish the lab ([§11](#11-lab-fix-the-broken-api)) and the assignment ([§12](#12-assignment-productscontroller)), and push them.
- [ ] Add PUT, PATCH and DELETE to your own `TasksController` from Session 08.
- [ ] Add post-response tests to your Postman collection ([§7](#7-testing-status-codes-in-postman)) and run it.
- [ ] Think: when you return 404, what should the response **body** look like? (Session 10 answers this.)

**Think about:**

1. A user clicks "Mark as done" on a task. Which method and URL?
2. Your client times out on a `POST /api/orders` and retries. What can go wrong? What about a `PUT /api/orders/7`?
3. The second `DELETE /api/tasks/4` returns 404. Is DELETE still idempotent?
4. A logged-in user without the admin role calls an admin endpoint. 401 or 403?
5. What does `return Ok(task);` send when `task` is `null`?
6. A client sends `{"title": ""}` to create a task. 400 or 422? And closing a task that's already closed?

<details>
<summary>Answers</summary>

1. `PATCH /api/tasks/{id}` with `{"isCompleted": true}`: you change one field of an existing task (§3.2). Not `POST /api/tasks/complete/{id}`, and never a GET.
2. The POST may have worked the first time, so the retry creates a **second order** (POST isn't idempotent). The PUT sets the same values again: harmless (§4.3).
3. Yes. Idempotency is about the **effect on the server**: after one or two DELETEs the task is gone either way. The status code may differ (§4.2).
4. **403**: the server knows who they are; they just aren't allowed (§5.5).
5. **204 No Content** with an empty body, not 200 and not 404 (§5.6). Check for `null` and return `NotFound()`.
6. An empty required field is invalid input → **400**. Closing an already-closed task is a valid request that breaks a business rule → **422** (§5.3).

</details>

---

## 14. Links

**HTTP methods, safety and idempotency**

| Topic | Link |
|---|---|
| RFC 9110: HTTP Semantics (methods §9, status codes §15) | <https://www.rfc-editor.org/rfc/rfc9110> |
| MDN: HTTP request methods | <https://developer.mozilla.org/docs/Web/HTTP/Reference/Methods> |
| MDN: Safe (HTTP methods) | <https://developer.mozilla.org/docs/Glossary/Safe/HTTP> |
| MDN: Idempotent | <https://developer.mozilla.org/docs/Glossary/Idempotent> |
| JSON Merge Patch (RFC 7396) | <https://www.rfc-editor.org/rfc/rfc7396> |
| JSON Patch in ASP.NET Core | <https://learn.microsoft.com/aspnet/core/web-api/jsonpatch> |
| The HTTP QUERY method (IETF draft) | <https://datatracker.ietf.org/doc/draft-ietf-httpbis-safe-method-w-body/> |
| The Idempotency-Key header (IETF draft) | <https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/> |
| .NET HTTP resilience (retries, `DisableForUnsafeHttpMethods`) | <https://learn.microsoft.com/dotnet/core/resilience/http-resilience> |

**Status codes**

| Topic | Link |
|---|---|
| MDN: HTTP response status codes | <https://developer.mozilla.org/docs/Web/HTTP/Reference/Status> |
| Controller action return types | <https://learn.microsoft.com/aspnet/core/web-api/action-return-types> |
| `ControllerBase` methods (`Ok`, `NotFound`, `Conflict`…) | <https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.controllerbase> |
| `StatusCodes` constants | <https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.statuscodes> |
| Model validation (`[Required]`, automatic 400) | <https://learn.microsoft.com/aspnet/core/mvc/models/validation> |
| Handle errors in web APIs (Problem Details) | <https://learn.microsoft.com/aspnet/core/web-api/handle-errors> |
| RFC 9457: Problem Details for HTTP APIs | <https://www.rfc-editor.org/rfc/rfc9457> |

**Testing and debugging**

| Topic | Link |
|---|---|
| Postman: write scripts and tests | <https://learning.postman.com/docs/tests-and-scripts/write-scripts/test-scripts/> |
| `.http` files in Visual Studio | <https://learn.microsoft.com/aspnet/core/test/http-files> |
| Debug ASP.NET Core (VS) | <https://learn.microsoft.com/visualstudio/debugger/how-to-enable-debugging-for-aspnet-applications> |
| Debugging C# in VS Code | <https://code.visualstudio.com/docs/csharp/debugging> |
