# Sessions 11 & 12 — API Versioning · Pagination, Filtering & Sorting (Study Notes)

> **Course:** Backend Development with .NET — Andalusia Academy
> **Sessions:** 11 · Week 3 · 2 hours — and — 12 · Week 4 · 2.5 hours
> **Source decks:** Session 11 <https://seifmansour.com/courses/dotnet-backend/11> · Session 12 <https://seifmansour.com/courses/dotnet-backend/12>
> Two sessions about **growing an API without breaking it**. Session 11: change the **shape** of a response safely with **versions**. Session 12: return **big lists** safely with **pagination, filters and sorting**.

> ℹ️ **.NET 10, C# 14, Asp.Versioning 10.2.1.** Every sample and response here was run on ASP.NET Core 10. Fixes to the decks are marked ⚠️ **Correction**; newer extras are marked 🆕 (optional reading).

> Diagrams are written in **Mermaid**. They render on GitHub, Azure DevOps Wiki, Notion, and in VS Code with the *Markdown Preview Mermaid Support* extension.

---

## Table of Contents

1. [Session Goals & Agenda](#1-session-goals--agenda)
2. [Before You Start](#2-before-you-start)

**Part A — Session 11: API Versioning**

3. [Why Versioning Exists](#3-why-versioning-exists)
4. [The Three Versioning Strategies](#4-the-three-versioning-strategies)
5. [Asp.Versioning Setup](#5-aspversioning-setup)
6. [Deprecation & Real-World Conventions](#6-deprecation--real-world-conventions)

**Part B — Session 12: Pagination, Filtering & Sorting**

7. [Why Pagination Exists](#7-why-pagination-exists)
8. [Offset vs Cursor Pagination](#8-offset-vs-cursor-pagination)
9. [Implementing Offset Pagination](#9-implementing-offset-pagination)
10. [🆕 Implementing Cursor Pagination](#10--implementing-cursor-pagination)
11. [Filtering & Sorting](#11-filtering--sorting)

**Both sessions**

12. [Debugging Versioning & Paging](#12-debugging-versioning--paging)
13. [Common Mistakes](#13-common-mistakes)
14. [Summary](#14-summary)
15. [Lab (Session 11): Evolve a UserController from v1 to v2](#15-lab-session-11-evolve-a-usercontroller-from-v1-to-v2)
16. [Lab (Session 12): Paginated Task List Endpoint](#16-lab-session-12-paginated-task-list-endpoint)
17. [Assignment (Session 11): Versioned Task API](#17-assignment-session-11-versioned-task-api)
18. [Assignment (Session 12): Composable Task List](#18-assignment-session-12-composable-task-list)
19. [Before Next Session](#19-before-next-session)
20. [Links](#20-links)

---

## 1. Session Goals & Agenda

**Session 11 — by the end you can:**

- Explain **why** APIs need versions.
- Compare the **three** versioning strategies and pick one.
- Add **URL versioning** with Asp.Versioning.
- Mark an old version **deprecated**.

**Session 12 — by the end you can:**

- Write **offset** pagination (and see how **cursor** pagination works).
- Build one **filter + sort** model that combines with paging.
- Return **pagination metadata** with the data.
- **Cap** the page size and **whitelist** sort fields on the server.

**The big idea:** your API is a **contract** with clients you don't control. Versions let the **shape** change without breaking them; pagination keeps the **size** of every response under control.

```mermaid
flowchart LR
    API["Your API<br/>a contract"] --> V["Session 11<br/>versions"]
    API --> P["Session 12<br/>pages"]
    V --> V1["v1 keeps working<br/>v2 changes the shape"]
    P --> P1["never all rows<br/>always metadata"]
```

**Session 11 agenda**

| Time | Topic | Type | Duration |
|---|---|---|---|
| 0:00 | The problem — why versioning exists | Discussion | 15 min |
| 0:15 | The three versioning strategies | Theory | 25 min |
| 0:40 | Live demo — Asp.Versioning setup | Demo | 25 min |
| 1:05 | Break | — | 10 min |
| 1:15 | Lab — evolve a UserController v1 to v2 | Lab | 30 min |
| 1:45 | Deprecation strategies & real-world conventions | Theory | 15 min |

**Session 12 agenda**

| Time | Topic | Type | Duration |
|---|---|---|---|
| 0:00 | Why pagination exists | Theory | 10 min |
| 0:10 | Offset vs cursor pagination | Theory | 20 min |
| 0:30 | Implementing offset pagination in .NET | Demo | 25 min |
| 0:55 | Filtering conventions | Theory + Demo | 20 min |
| 1:15 | Break | — | 10 min |
| 1:25 | Sorting conventions | Theory + Demo | 15 min |
| 1:40 | Lab — paginated task list endpoint | Lab | 35 min |
| 2:15 | Wrap-up & discussion | Discussion | 15 min |

---

## 2. Before You Start

Every demo is a **Web API** in [`Demo/Session11-12.Demo.slnx`](Demo/Session11-12.Demo.slnx). It runs until **Ctrl+C**; send requests from the project's **`.http` file** or Postman (same setup as [Session 10 §2](../Session10/dotnet-backend-session-10-notes.md#2-before-you-start)).

| Project | Port | Sections |
|---|---|---|
| `Session11.Versioning` | 5110 | §3–§6: v1/v2 users, query and header versions, deprecation |
| `Session12.Pagination` | 5111 | §8–§10: offset paging, the offset problem, cursor paging |
| `Session12.FilteringSorting` | 5112 | §11: search, filters, whitelisted sort, paging |
| `Session12.CommonMistakes` | 5113 | §13: `/api/wrong/…` next to `/api/right/…` |

- **Visual Studio 2026:** right-click a project → **Set as Startup Project** → **Ctrl+F5** → open its `.http` file → **Send request**.
- **VS Code / terminal:** in the `Demo` folder, `dotnet run --project Session12.Pagination`, then **Send Request** in the `.http` file (REST Client extension).

**New this time:**

- **A NuGet package** (your first third-party one): `dotnet add package Asp.Versioning.Mvc`. `dotnet build` downloads it.
- **Response headers** matter: versioning talks to clients through headers. Read the **Headers** tab in Postman.
- **Query strings** like `?page=2&pageSize=5&sortBy=title`. Postman's **Params** tab builds them for you.

> ℹ️ **No Lab solution.** Both labs and both assignments are described step by step in [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md).

---

# Part A — Session 11: API Versioning

## 3. Why Versioning Exists

> ▶ **Run it:** `Session11.Versioning` — send the requests in `Session11.Versioning.http`.

**APIs are contracts.** Once a client uses your API, changing the contract breaks that client.

### 3.1 The breaking change problem

A mobile app calls `GET /api/users/{id}` and reads `name`. A new client wants `firstName` and `lastName` instead. **If you just rename the field, every app that reads `name` breaks.** With versions, both shapes live side by side:

```text
GET /api/v1/users/1   →  { "id": 1, "name": "Ahmed Hassan" }
GET /api/v2/users/1   →  { "id": 1, "firstName": "Ahmed", "lastName": "Hassan", "createdAt": "…" }
```

```mermaid
flowchart LR
    subgraph NOV["❌ Rename in place"]
        direction TB
        A1["Old app reads<br/>name"] --> A2["API now sends<br/>firstName"]
        A2 --> A3["name is missing<br/>app breaks"]
    end
    subgraph WV["✅ New version"]
        direction TB
        B1["Old app"] --> B2["/api/v1<br/>name"]
        B3["New app"] --> B4["/api/v2<br/>firstName, lastName"]
    end
    NOV ~~~ WV
```

### 3.2 Why clients can't update instantly

**You can deploy the backend in minutes. Clients can't follow that fast:**

- **Mobile apps** wait days for store review, and some users **never** update.
- **Enterprise clients** release a few times a year.
- **Partners** and **old scripts** follow their own plans, or nobody updates them at all.

### 3.3 Breaking vs non-breaking changes

> **"Never make breaking changes to an existing version. Create a new version instead."**

| Change | Breaking? |
|---|---|
| **Add** an optional field, endpoint or query parameter | ✅ No: old clients ignore it |
| **Remove** or **rename** a field | ❌ Yes |
| **Change a field's type** (`"price": 750` → `"price": {…}`) | ❌ Yes |
| **Add a required** field to a request | ❌ Yes: old requests now get 400 |
| **Change a status code** (200 → 201) | ⚠️ Often |

```mermaid
flowchart TD
    C{"Could an existing<br/>client break?"} -->|"no: only<br/>additions"| SAME["Ship it in<br/>the same version"]
    C -->|"yes: remove, rename,<br/>retype, require"| NEW["New version<br/>v1 stays"]
    NEW --> DEP["Deprecate v1<br/>announce a sunset"]
```

---

## 4. The Three Versioning Strategies

### 4.1 At a glance

| Strategy | Request | Good | Bad |
|---|---|---|---|
| **URL path** ✅ | `GET /api/v1/users` | Visible, easy to test, works everywhere | The URL changes between versions |
| **Query string** | `GET /api/users?api-version=1.0` | Clean path | Easy to forget; some caches ignore it |
| **Header** | `Api-Version: 1.0` | Cleanest URLs | Invisible; can't test in a browser bar |

```mermaid
flowchart LR
    REQ["Request"] --> U["URL path<br/>/api/v2/users/1"]
    REQ --> Q["Query string<br/>?api-version=2.0"]
    REQ --> H["Header<br/>Api-Version: 2.0"]
    U --> R["Asp.Versioning<br/>reads the version"]
    Q --> R
    H --> R
    R --> C["Picks the<br/>v2 action"]
```

### 4.2 URL path versioning — the course choice

```text
GET /api/v1/users/42
GET /api/v2/users/42
```

**Course convention:** URL versions with **whole numbers** (`v1`, `v2`) in every session from now on. You always see which version you call, and it works in a browser, curl and every proxy.

### 4.3 Query string and header versioning in the demo

The demo's `ProductsController` has **no version in its URL**. Two actions, one per version, are picked by `?api-version=` or the `Api-Version` header:

```csharp
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    [HttpGet("{id}")]
    [MapToApiVersion("1.0")]
    public IActionResult GetV1(int id) => Ok(new { id, name = "Keyboard", price = 750 });

    [HttpGet("{id}")]
    [MapToApiVersion("2.0")]
    public IActionResult GetV2(int id, ApiVersion version) =>
        Ok(new { id, name = "Keyboard", price = new { amount = 750, currency = "EGP" }, version = version.ToString() });
}
```

| Request | Status | Result |
|---|---|---|
| `GET /api/products/7?api-version=1.0` | 200 | `{"id":7,"name":"Keyboard","price":750}` |
| `GET /api/products/7` + `Api-Version: 2.0` | 200 | `{"id":7,"name":"Keyboard","price":{"amount":750,"currency":"EGP"},"version":"2.0"}` |
| `GET /api/products/7` (no version) | **400** | `"title":"Unspecified API version"` |
| `GET /api/products/7?api-version=3.0` | **400** | `"title":"Unsupported API version"` |
| `?api-version=1.0` **and** `Api-Version: 2.0` | **400** | `"title":"Ambiguous API version"` |

The errors are ProblemDetails ([Session 10 §4](../Session10/dotnet-backend-session-10-notes.md#4-the-problemdetails-standard)), with a `code` such as `"UnsupportedApiVersion"`. The demo accepts URL, query **and** header versions at once with `ApiVersionReader.Combine(...)`.

---

## 5. Asp.Versioning Setup

> ▶ **Run it:** `Session11.Versioning` — `dotnet run --project Session11.Versioning`.

### 5.1 Install the packages

```bash
dotnet add package Asp.Versioning.Mvc
```

```bash
dotnet add package Asp.Versioning.Mvc.ApiExplorer
```

`Asp.Versioning.Mvc` does the version routing. `.ApiExplorer` describes each version for **Swagger** (Session 13).

> ℹ️ Tutorials that use `Microsoft.AspNetCore.Mvc.Versioning` are **outdated**: these packages replaced it.

### 5.2 Configure it in `Program.cs`

The deck's configuration:

```csharp
builder.Services.AddControllers();
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
```

| Option | What it does |
|---|---|
| `DefaultApiVersion` | The version used when a request doesn't name one |
| `AssumeDefaultVersionWhenUnspecified` | Use that default instead of answering 400 |
| `ReportApiVersions` | Adds the `api-supported-versions` header to every response |
| `GroupNameFormat`, `SubstituteApiVersionInUrl` | For Swagger: groups named `v1`, `v2`, and real version numbers in the URLs |

> ⚠️ **Correction:** the deck's code works but gives **three build warnings** (AV0013, AV0015, AV0016). This version builds with **0 warnings**:
> ```csharp
> builder.Services.AddProblemDetails();
> builder.Services.AddApiVersioning(options =>
> {
>     options.DefaultApiVersion = new ApiVersion(1, 0);
>     options.ReportApiVersions = true;
>     options.ApiVersionReader = new UrlSegmentApiVersionReader();   // URL only: what the course uses
> })
> .AddMvc()                                    // version controllers
> .AddApiExplorer(options =>
> {
>     options.GroupNameFormat = "'v'VVV";
>     options.SubstituteApiVersionInUrl = true;
> });
> ```

> ⚠️ **`AssumeDefaultVersionWhenUnspecified` does nothing for URL versions.** `GET /api/users/1` (no `v1`) matches no route, so it's **404** with or without the option. It only helps query and header versioning.

### 5.3 The v1 controller

```csharp
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/users")]
public class UsersV1Controller : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult Get(int id) =>
        Ok(new { id, name = "Ahmed Hassan" });
}
```

- `[ApiVersion("1.0")]`: this controller handles version 1.0.
- `v{version:apiVersion}`: the part after `v` in the URL is read as the version.
- `{ id, name }` is **the v1 contract**: v1 clients depend on exactly this shape.

### 5.4 The v2 controller — the breaking change

```csharp
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/users")]
public class UsersV2Controller : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult Get(int id) =>
        Ok(new
        {
            id,
            firstName = "Ahmed",
            lastName = "Hassan",
            createdAt = DateTime.UtcNow,
        });
}
```

**Same project, same route.** Asp.Versioning sends each request to the right controller from the URL.

```mermaid
flowchart LR
    R1["GET /api/v1/users/1"] --> AV["Asp.Versioning<br/>reads v1 / v2"]
    R2["GET /api/v2/users/1"] --> AV
    AV -->|"1.0"| C1["UsersV1Controller<br/>id, name"]
    AV -->|"2.0"| C2["UsersV2Controller<br/>id, firstName, lastName"]
    AV -->|"3.0 / abc"| E["404 / 400<br/>ProblemDetails"]
```

### 5.5 Testing both versions

```text
GET /api/v1/users/1   → 200  {"id":1,"name":"Ahmed Hassan"}
GET /api/v2/users/1   → 200  {"id":1,"firstName":"Ahmed","lastName":"Hassan","createdAt":"2026-12-13T19:30:47.7082231Z"}
```

Every response carries `api-supported-versions: 1.0, 2.0` (while no version is deprecated).

| Request | Status | Why |
|---|---|---|
| `GET /api/v3/users/1` | **404** | No controller has 3.0 |
| `GET /api/vabc/users/1` | **400** | `abc` isn't a version |
| `GET /api/users/1` | **404** | The route needs `v…` |

---

## 6. Deprecation & Real-World Conventions

> ▶ **Run it:** `Session11.Versioning` — the first two requests in `Session11.Versioning.http`. Look at the **response headers**.

When v2 ships, v1 doesn't vanish. **Deprecated** = still works, please move. **Sunset** = the date it stops working.

```mermaid
flowchart LR
    A["v1 live"] --> B["v2 released"]
    B --> C["v1 deprecated<br/>Deprecation header"]
    C --> D["Sunset date<br/>announced"]
    D --> E["v1 removed<br/>404"]
```

### 6.1 Mark a version deprecated

```csharp
[ApiController]
[ApiVersion("1.0", Deprecated = true)]
[Route("api/v{version:apiVersion}/users")]
public class UsersV1Controller : ControllerBase { … }
```

v1 **still works**. The response headers now say:

```text
api-supported-versions: 2.0
api-deprecated-versions: 1.0
```

> ⚠️ **Correction:** the deck also shows `Sunset` and `Deprecation: true` headers. `Deprecated = true` **alone** sends only the two above; the other two need **policies** (§6.2).

> ⚠️ Once v1 is deprecated it **moves** from `api-supported-versions` to `api-deprecated-versions`. So the assignment's "`api-supported-versions: 1.0, 2.0`" and "v1 deprecated" can't both be true. Check with the instructor ([§17](#17-assignment-session-11-versioned-task-api)).

### 6.2 🆕 Sunset and Deprecation headers with policies

Describe the plan once in `Program.cs` and Asp.Versioning writes the standard headers:

```csharp
builder.Services.AddApiVersioning(options =>
{
    // …
    options.Policies.Deprecate("Users", 1.0)
        .Effective(new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero))
        .Link("https://example.com/docs/v1-deprecation");
    options.Policies.Sunset("Users", 1.0)
        .Effective(new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero))
        .Link("https://example.com/docs/migrate-to-v2");
})
```

`GET /api/v1/users/1` now returns:

```text
api-supported-versions: 2.0
api-deprecated-versions: 1.0
Sunset: Fri, 01 Jan 2027 00:00:00 GMT
Link: <https://example.com/docs/migrate-to-v2>; rel="sunset"
Link: <https://example.com/docs/v1-deprecation>; rel="deprecation"
Deprecation: @1780272000
```

- `Deprecation` (RFC 9745): deprecated **since** this moment (Unix seconds = 2026-06-01).
- `Sunset` (RFC 8594): the version **stops working** on this date.
- `Link`: where to read the migration guide.

> ⚠️ **`"Users"` is the API name.** Asp.Versioning names `UsersV1Controller`'s API **`UsersV`**, so the policy matched nothing until we added `[ControllerName("Users")]` to both user controllers.

### 6.3 How long to keep old versions, and how to number them

| Audience | Keep old versions at least |
|---|---|
| Internal APIs, startups | 3–6 months |
| Public APIs with mobile apps | 12–18 months |
| Enterprise / B2B | 2+ years |

- **Whole numbers** (`v1`, `v2`): GitHub and most public APIs. **The course uses these.**
- **Dates** (`2024-01-01`): Stripe pins each customer to a date and keeps every old version working.
- Bump the version **only for breaking changes**.

---

# Part B — Session 12: Pagination, Filtering & Sorting

## 7. Why Pagination Exists

An endpoint that returns **every row** eventually runs out of memory, floods the network and freezes the client. **Once data grows, pagination is required, not optional.**

```mermaid
flowchart LR
    subgraph UNB["❌ GET /api/tasks"]
        direction TB
        U1["1,000,000 rows<br/>in memory"] --> U2["50 MB JSON"]
        U2 --> U3["timeout or<br/>frozen app"]
    end
    subgraph PAG["✅ GET /api/tasks?page=1"]
        direction TB
        P1["20 rows"] --> P2["a few KB<br/>+ metadata"]
        P2 --> P3["fast, and the client<br/>knows what's next"]
    end
    UNB ~~~ PAG
```

**Rule:** every list endpoint has a **default page size** and a **maximum** the server enforces.

---

## 8. Offset vs Cursor Pagination

> ▶ **Run it:** `Session12.Pagination` — send the requests in `Session12.Pagination.http` **from top to bottom**.

### 8.1 Side by side

| | **Offset** | **Cursor** |
|---|---|---|
| Request | `?page=2&pageSize=20` | `?cursor=eyJpZCI6MjB9&pageSize=20` |
| Means | "Skip `(page−1) × pageSize` rows" | "Rows after the one I saw last" |
| Jump to page 7 | ✅ Yes | ❌ Next only |
| Rows added while paging | ❌ Duplicates or skips | ✅ Stable |
| Very deep pages | ❌ Slow | ✅ Fast |
| Best for | Admin tables, task lists | Feeds, infinite scroll, transactions |

**Course approach:** **offset** pagination. [§10](#10--implementing-cursor-pagination) shows cursor pagination for comparison.

### 8.2 Which one should I use?

```mermaid
flowchart TD
    Q1{"Users jump to<br/>page N?"} -->|"yes"| OFF["Offset<br/>page + pageSize"]
    Q1 -->|"no: next only"| Q2{"Data changes often<br/>while paging?"}
    Q2 -->|"yes: feed,<br/>transactions"| CUR["Cursor"]
    Q2 -->|"no"| OFF
```

### 8.3 The offset instability problem

Offset pages are worked out **when each request runs**. Add a row between page 1 and page 2, and everything shifts by one. The demo (newest first, 5 per page):

```text
1) GET  /api/tasks?page=1&pageSize=5   → ids 47, 46, 45, 44, 43
2) POST /api/tasks {"title":"A brand new task"}   → 201, id 48 (the newest)
3) GET  /api/tasks?page=2&pageSize=5   → ids 43, 42, 41, 40, 39     ← 43 AGAIN
```

```mermaid
flowchart TD
    A["Page 1 request<br/>47 46 45 44 43"] --> B["New task 48<br/>inserted at the top"]
    B --> C["Everything shifts<br/>43 is now 6th"]
    C --> D["Page 2 = skip 5<br/>43 42 41 40 39"]
    D --> E["43 shown twice<br/>no error anywhere"]
```

Deleting a row does the opposite: one item is **skipped**. Fine for a task list; **a real bug** for a feed or bank history.

---

## 9. Implementing Offset Pagination

> ▶ **Run it:** `Session12.Pagination` — `dotnet run --project Session12.Pagination`.

Three pieces: **`PaginationParams`** (input), **`PagedResult<T>`** (output) and **`Skip`/`Take`** in the service. Controllers stay free of paging logic.

```mermaid
flowchart LR
    QS["?page=2&pageSize=5"] -->|"[FromQuery]"| PP["PaginationParams<br/>clamps values"]
    PP --> SV["Service<br/>Count, Skip, Take"]
    SV --> PR["PagedResult&lt;T&gt;<br/>data + metadata"]
    PR --> JSON["200 JSON"]
```

### 9.1 `PaginationParams`: never trust the client's page size

```csharp
public class PaginationParams
{
    private const int MaxPageSize = 100;
    private int _page = 1;
    private int _pageSize = 20;

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }
}
```

Model binding calls the **setters**, so the values are fixed **before your action runs**. Without a cap, `?pageSize=1000000` returns everything again.

> ⚠️ **Correction:** the deck's class only caps the **top** (`value > MaxPageSize ? MaxPageSize : value`). With it, `?pageSize=0` returns `"totalPages": 2147483647` and `"hasNextPage": true`, so a client following `hasNextPage` loops **forever**; `?pageSize=-5` gives `"totalPages": -9`. **Clamp both ends**, as above. (The demo keeps the deck's class under `/api/tasks/deck` to compare.)

### 9.2 `PagedResult<T>`: the response wrapper

```csharp
public class PagedResult<T>
{
    public IEnumerable<T> Data { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}
```

The last three are **computed**, so clients never work them out themselves. It's **generic** (`<T>`, [Session 07](../Session07/dotnet-backend-session-07-notes.md)): the same class pages tasks, users, anything.

`GET /api/tasks?page=2&pageSize=5` (47 tasks):

```json
{
  "data": [
    { "id": 42, "title": "Fix login bug #42", "isCompleted": true, "createdAt": "2026-01-03T02:00:00Z" },
    { "id": 41, "title": "Team meeting notes #41", "isCompleted": false, "createdAt": "2026-01-03T01:00:00Z" },
    { "id": 40, "title": "Deploy to staging #40", "isCompleted": false, "createdAt": "2026-01-03T00:00:00Z" },
    { "id": 39, "title": "Client meeting prep #39", "isCompleted": true, "createdAt": "2026-01-02T23:00:00Z" },
    { "id": 38, "title": "Review pull request #38", "isCompleted": false, "createdAt": "2026-01-02T22:00:00Z" }
  ],
  "page": 2,
  "pageSize": 5,
  "totalCount": 47,
  "totalPages": 10,
  "hasNextPage": true,
  "hasPreviousPage": true
}
```

That's enough for the client to draw "Previous · 2 of 10 · Next" without another request.

### 9.3 `Skip` / `Take` in the service

```csharp
public PagedResult<TaskItem> GetPage(PaginationParams p)
{
    var query = NewestFirst();
    var totalCount = query.Count();                 // BEFORE Skip/Take: the whole set
    var data = query.Skip((p.Page - 1) * p.PageSize)
                    .Take(p.PageSize)
                    .ToList();
    return new PagedResult<TaskItem> { Data = data, Page = p.Page, PageSize = p.PageSize, TotalCount = totalCount };
}
```

| Page | `Skip` | `Take` | Items |
|---|---|---|---|
| 1 | 0 | 5 | 47 46 45 44 43 |
| 2 | 5 | 5 | 42 41 40 39 38 |
| 10 | 45 | 5 | 2 1 |

**Count first, then Skip/Take**, so `totalCount` describes the whole set, not just this page.

### 9.4 🆕 Always sort before paging, and make the order unique

Pages only make sense in a **fixed order**. Sort first, and add a **tie-breaker** (usually `Id`) so rows with equal values keep their place:

```csharp
_tasks.AsQueryable().OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
```

---

## 10. 🆕 Implementing Cursor Pagination

> ▶ **Run it:** `Session12.Pagination` — the "Cursor pagination" requests at the end of `Session12.Pagination.http` (**restart the API first**).

**Optional.** The deck explains cursor pagination but doesn't build it; this is a small working version.

### 10.1 How it works

Instead of "skip 5 rows", the client says **"give me the rows after the last one I saw"**: `WHERE id < 43`, then take 5. A new row (id 48) sits **above** 43, so page 2 doesn't change.

### 10.2 The cursor

The cursor is the page's **last id**, as `{"id":43}` encoded in base64: `eyJpZCI6NDN9`. The client just sends it back without reading it.

### 10.3 The code

```csharp
public CursorPage<TaskItem> GetAfterCursor(int? lastId, int pageSize)
{
    pageSize = Math.Clamp(pageSize, 1, 100);
    var query = NewestFirst();
    if (lastId is not null)
    {
        query = query.Where(t => t.Id < lastId);    // WHERE id < @lastId: no OFFSET
    }

    // Ask for one extra item: if it exists, there is a next page.
    var items = query.Take(pageSize + 1).ToList();
    var page = items.Take(pageSize).ToList();
    return new CursorPage<TaskItem>
    {
        Data = page,
        PageSize = pageSize,
        NextCursor = items.Count > pageSize ? EncodeCursor(page[^1].Id) : null,
    };
}
```

The same experiment as §8.3, with cursors:

```text
1) GET  /api/tasks/cursor?pageSize=5                       → ids 47 46 45 44 43, "nextCursor": "eyJpZCI6NDN9"
2) POST /api/tasks {"title":"Another brand new task"}      → 201, id 48
3) GET  /api/tasks/cursor?cursor=eyJpZCI6NDN9&pageSize=5   → ids 42 41 40 39 38     ← no duplicate
4) GET  /api/tasks/cursor?cursor=not-a-cursor              → 400 "Invalid cursor"
```

```mermaid
flowchart LR
    P1["Page 1<br/>47..43"] -->|"nextCursor<br/>id 43"| C["Client keeps<br/>the cursor"]
    N["New task 48<br/>inserted"] -.-> DB["Tasks"]
    C --> P2["Page 2: id #lt; 43<br/>42..38"]
    DB --> P2
```

- There's **no `totalCount`** and no page numbers: counting the whole table is the cost cursors avoid.
- Taking **one extra** item tells you whether a next page exists.
- A broken cursor is the client's mistake → **400**, not 500.

---

## 11. Filtering & Sorting

> ▶ **Run it:** `Session12.FilteringSorting` — send the requests in `Session12.FilteringSorting.http`.

Filters and sorting are **query parameters**. One model that **inherits** from `PaginationParams` covers them all, and every combination works.

### 11.1 Filtering conventions

```text
GET /api/tasks?isCompleted=true
GET /api/tasks?search=meeting
GET /api/tasks?search=meeting&isCompleted=false
```

- All filters combine with **AND**.
- A filter the client didn't send means **"no filter"**, so make them **nullable** (`bool?`). A plain `bool` defaults to `false` and silently hides results ([§13](#13-common-mistakes), mistake 10).
- Adding a new optional filter is **not** a breaking change ([§3.3](#33-breaking-vs-non-breaking-changes)).

### 11.2 `TaskFilterParams`: one model for everything

```csharp
public class TaskFilterParams : PaginationParams
{
    public string? Search { get; set; }                  // ?search=meeting
    public bool? IsCompleted { get; set; }               // ?isCompleted=false
    public string? SortBy { get; set; } = "createdAt";   // ?sortBy=title
    public string? Order { get; set; } = "asc";          // ?order=desc
}
```

Because it inherits `PaginationParams`, one model binds page, size, filters and sorting **in one step**, and the page-size cap still applies.

### 11.3 Applying filters in the service

```csharp
var query = _tasks.AsQueryable();

if (!string.IsNullOrWhiteSpace(filters.Search))
    query = query.Where(t => t.Title.Contains(filters.Search, StringComparison.OrdinalIgnoreCase));

if (filters.IsCompleted.HasValue)
    query = query.Where(t => t.IsCompleted == filters.IsCompleted.Value);
```

Each `if` adds a `Where` **only when the client sent that filter**. Nothing runs until `Count()` or `ToList()`.

| Request (47 tasks) | `totalCount` |
|---|---|
| `/api/tasks` | 47 |
| `/api/tasks?isCompleted=true` | 15 |
| `/api/tasks?search=MEETING` | 18 (case doesn't matter) |
| `/api/tasks?search=meeting&isCompleted=false` | 12 |
| `/api/tasks?isCompleted=yes` | **400**: `"The value 'yes' is not valid for IsCompleted."` |

### 11.4 Sorting: always a whitelist

**Convention:** `?sortBy=createdAt&order=desc`.

> **Security:** never pass `sortBy` straight into `ORDER BY` or reflection. It's an injection risk and lets clients sort by **hidden** fields. Only accept names from a fixed list.

```csharp
private static readonly Dictionary<string, Expression<Func<TaskItem, object>>> AllowedSort =
    new(StringComparer.OrdinalIgnoreCase)                   // Title = title
    {
        ["title"] = t => t.Title,
        ["createdAt"] = t => t.CreatedAt,
        ["isCompleted"] = t => t.IsCompleted,
    };

var keySelector = AllowedSort.TryGetValue(filters.SortBy ?? "", out var selector)
    ? selector
    : AllowedSort["createdAt"];                             // unknown → the default, no crash
var descending = string.Equals(filters.Order, "desc", StringComparison.OrdinalIgnoreCase);

var sorted = descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
query = descending ? sorted.ThenByDescending(t => t.Id) : sorted.ThenBy(t => t.Id);   // tie-breaker (§9.4)
```

> ⚠️ **Correction: three problems with the deck's whitelist.**
> 1. It uses `Func<TaskItem, object>`, which **doesn't compile** on an `IQueryable` (**CS0266**). Use **`Expression<Func<…>>`**, as above.
> 2. An unknown `sortBy` (or `Title` with a capital T) means **no sorting at all**. The version above falls back to `createdAt` and ignores case.
> 3. `?order=DESC` sorts **ascending**, because `== "desc"` is case-sensitive. Use `string.Equals(…, OrdinalIgnoreCase)`.

```mermaid
flowchart TD
    S["?sortBy=…"] --> W{"In the whitelist?<br/>any case"}
    W -->|"yes"| K["Use that field"]
    W -->|"no / missing"| DEF["Default:<br/>createdAt"]
    K --> O{"order = desc?<br/>any case"}
    DEF --> O
    O -->|"yes"| DESC["OrderByDescending<br/>+ ThenByDescending Id"]
    O -->|"no"| ASC["OrderBy<br/>+ ThenBy Id"]
```

### 11.5 The order of operations

**Filter → count → sort → page.** Swap any two and the results are wrong ([§13](#13-common-mistakes) shows each):

```mermaid
flowchart LR
    A["All tasks"] --> F["1 Filter<br/>Where"]
    F --> C["2 Count<br/>totalCount"]
    C --> S["3 Sort<br/>OrderBy + ThenBy"]
    S --> P["4 Page<br/>Skip + Take"]
    P --> R["PagedResult"]
```

### 11.6 A thin controller

```csharp
[HttpGet]
public IActionResult GetAll([FromQuery] TaskFilterParams filters) =>
    Ok(service.GetAll(filters));
```

`[FromQuery]` fills **every** property from the query string at once (names ignore case: `?pagesize=5` works). The service does the rest.

The deck's combined example, `?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title`:

```text
"data": ids 23, 31, 47, 7, 20     (all "…meeting…", all not completed, sorted by title)
"page": 1, "pageSize": 5, "totalCount": 12, "totalPages": 3, "hasNextPage": true, "hasPreviousPage": false
```

(`#7` comes after `#47` because titles sort as **text**, character by character.)

---

# Both sessions

## 12. Debugging Versioning & Paging

| Symptom | What to check |
|---|---|
| 404 on `/api/v2/…` | `[ApiVersion("2.0")]` on the controller and `v{version:apiVersion}` in the route |
| 400 "Unspecified API version" | A query/header-versioned endpoint was called without a version |
| No `Deprecation`/`Sunset` header | Policies configured? API name right (`[ControllerName]`)? |
| `totalCount` too small | Does `Count()` run **before** `Skip`? |
| A filter is ignored | Breakpoint on the action → **Locals** → is that property `null`? |
| `pageSize` not capped | Breakpoint **inside** the setter |
| Sort looks random | Unknown or wrongly cased `sortBy`? Missing tie-breaker? |

> **Try it:** in `Session12.FilteringSorting`, put a breakpoint on the `return new PagedResult…` line and send `?search=meeting&isCompleted=false&pageSize=5&sortBy=title`. In **Locals**, `totalCount` is 12 and `data` has 5 items.

---

## 13. Common Mistakes

> ▶ **Run it:** `Session12.CommonMistakes` (port 5113) and its `.http` file. Every ❌ request has a ✅ twin. The versioning mistakes show up in `Session11.Versioning.http`.

**Versioning (Session 11)**

| # | Mistake | What goes wrong | Do this instead |
|---|---|---|---|
| 1 | Renaming or removing a field in an existing version | Clients reading it break | A new version |
| 2 | Removing v1 the day v2 ships | Clients that haven't moved get **404** | Deprecate, announce a sunset, then remove |
| 3 | Expecting `Deprecated = true` to send `Sunset` | Only `api-deprecated-versions` appears | Policies (§6.2) |
| 4 | `AssumeDefaultVersionWhenUnspecified` with URL versions | `/api/users/1` is still **404** | Always put the version in the URL |
| 5 | Policy name `"Users"` for `UsersV1Controller` | Matches nothing | `[ControllerName("Users")]` |

**Paging, filtering, sorting (Session 12)** — what the demo returns:

| # | Mistake | What goes wrong | Do this instead |
|---|---|---|---|
| 6 | Returning the whole table | All 47 rows (imagine 1,000,000) | A default page size |
| 7 | No maximum page size | `?pageSize=1000000` → everything | Clamp → `"pageSize": 100` |
| 8 | Only an upper limit (the deck's class) | `?pageSize=0` → `hasNextPage: true` forever | `Math.Clamp(value, 1, 100)` |
| 9 | Counting **after** `Skip`/`Take` | `"totalCount": 5, "hasNextPage": false` | Count first → `47`, `true` |
| 10 | `bool isCompleted` instead of `bool?` | No parameter = `false`: **32 of 47**, completed tasks hidden | `bool?` → 47 |
| 11 | Sorting **after** `Skip`/`Take` | "Newest first" → ids **5,4,3,2,1** | Sort first → **47,46,45,44,43** |
| 12 | Sorting by any property name | `?sortBy=Priority` → **500**; `?sortBy=InternalNote` leaks a hidden field's order | A whitelist dictionary |
| 13 | Case-sensitive `sortBy`/`order` | `?sortBy=Title`, `?order=DESC` ignored | `OrdinalIgnoreCase` |

---

## 14. Summary

**Session 11**

- **APIs are contracts.** Clients can't update instantly, so never break an existing version.
- **Adding** optional things is safe; **removing, renaming, retyping or requiring** needs a **new version**.
- **URL versions** (`/api/v1/…`) are the course convention, with **Asp.Versioning**: `[ApiVersion]` + `v{version:apiVersion}` + `.AddMvc()`.
- **Deprecate before you remove.** `Deprecated = true` adds `api-deprecated-versions`; 🆕 policies add `Deprecation` and `Sunset`.

**Session 12**

- **Never return unbounded lists.** Every list has a default page size and a server-enforced max.
- **`PaginationParams`** clamps **both ends** (1 … 100). **`PagedResult<T>`** returns `data` + `totalCount`, `totalPages`, `hasNextPage`, `hasPreviousPage`.
- **Offset** pages are simple; **cursor** pages stay correct when data changes.
- **`TaskFilterParams : PaginationParams`** binds everything with `[FromQuery]`. Nullable filters = "no filter".
- **Whitelist sort fields**, ignore case, fall back to a default, add a tie-breaker. **Filter → count → sort → page.**

---

## 15. Lab (Session 11): Evolve a UserController from v1 to v2

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md#part-1--session-11-lab-evolve-a-usercontroller-from-v1-to-v2) — steps, skeletons, a Postman test table and hints. No solution project.

Starting from a v1 `UserController` that returns `{ "id": 1, "name": "Ahmed Hassan" }` (30 minutes):

1. Install `Asp.Versioning.Mvc` and `Asp.Versioning.Mvc.ApiExplorer`.
2. Add `AddApiVersioning` to `Program.cs` with default version 1.0.
3. Create `UsersV1Controller` and `UsersV2Controller` with the right `[ApiVersion]`.
4. v2 returns `id`, `firstName`, `lastName`, **`email`**, `createdAt`.
5. In Postman: `/api/v1/users/1` keeps the old shape; `/api/v2/users/1` has the new one.
6. **Stretch:** `Deprecated = true` on v1, then check for the `api-deprecated-versions` header.

```mermaid
flowchart LR
    P["Install<br/>packages"] --> C["Program.cs<br/>AddApiVersioning"]
    C --> V1["UsersV1Controller<br/>id, name"]
    C --> V2["UsersV2Controller<br/>+ email"]
    V1 --> T["Postman<br/>both shapes"]
    V2 --> T
    T --> D["Stretch:<br/>Deprecated = true"]
```

---

## 16. Lab (Session 12): Paginated Task List Endpoint

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md#part-2--session-12-lab-paginated-task-list-endpoint). No solution project.

Make `GET /api/tasks` support paging, filters and sorting, all together (35 minutes):

1. `PaginationParams`: `page`, `pageSize` (default 20, max 100 in the setter).
2. `PagedResult<T>`: `data`, `page`, `pageSize`, `totalCount`, and computed `totalPages` / `hasNextPage` / `hasPreviousPage`.
3. `TaskFilterParams : PaginationParams` with `Search`, `IsCompleted`, `SortBy`, `Order`.
4. `TaskService.GetAll`: filter, count, whitelist-sort, `Skip`/`Take`, return a `PagedResult`.
5. The controller takes `[FromQuery] TaskFilterParams filters`.
6. In Postman: `?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title` returns the right data and metadata.

```mermaid
flowchart LR
    M["Models/<br/>3 classes"] --> S["TaskService.GetAll<br/>filter, count, sort, page"]
    S --> C["Controller<br/>[FromQuery]"]
    C --> T["Postman<br/>combined query"]
```

---

## 17. Assignment (Session 11): Versioned Task API

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md#part-3--session-11-assignment-versioned-task-api). No solution code.

**What to build:**

- [ ] `Asp.Versioning.Mvc` configured in `Program.cs`, default version 1.0.
- [ ] `TasksV1Controller`: `id`, `title`, `isCompleted`.
- [ ] `TasksV2Controller`: `id`, `title`, `status` (`"pending"` / `"in-progress"` / `"completed"`), `dueDate`, `createdAt`.
- [ ] v1 marked `Deprecated = true`.

**Acceptance criteria:**

- [ ] `GET /api/v1/tasks` returns the old shape and the header `api-deprecated-versions: 1.0`.
- [ ] `GET /api/v2/tasks` returns the new shape with `status`.
- [ ] Both versions work at the same time.
- [ ] Response headers include `api-supported-versions: 1.0, 2.0` on every response.

> ℹ️ With v1 deprecated you'll actually see `api-supported-versions: 2.0` **and** `api-deprecated-versions: 1.0` (§6.1). Check with the instructor which one they expect.

**Bonus:** a custom middleware that adds a `Sunset` header (one year from today) when the requested version is deprecated.

```mermaid
flowchart TD
    R["GET /api/v?/tasks"] --> V{"version"}
    V -->|"v1"| T1["TasksV1Controller<br/>id, title, isCompleted"]
    V -->|"v2"| T2["TasksV2Controller<br/>id, title, status<br/>dueDate, createdAt"]
    T1 --> H1["api-deprecated-versions: 1.0<br/>bonus: Sunset"]
    T2 --> H2["api-supported-versions: 2.0"]
```

---

## 18. Assignment (Session 12): Composable Task List

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md#part-4--session-12-assignment-composable-task-list). No solution code.

**What to build:**

- [ ] `PaginationParams`, `PagedResult<T>` and `TaskFilterParams` in a `Models/` folder.
- [ ] `TaskService.GetAll(TaskFilterParams)` returns `PagedResult<TaskItem>`.
- [ ] Sort fields whitelisted in a dictionary; an unknown `sortBy` is rejected or defaulted.
- [ ] The controller binds the params with `[FromQuery]`.

**Acceptance criteria:**

- [ ] Every response has `totalCount`, `totalPages`, `hasNextPage` and `hasPreviousPage`.
- [ ] `pageSize` is capped at 100 whatever the client sends.
- [ ] `?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title` returns the right results and metadata.
- [ ] An unknown `sortBy` doesn't crash: it falls back to the default sort.

**Bonus:** `CreatedAfter` and `CreatedBefore` date filters. Check that `totalCount` is still right when combined with search and paging.

```mermaid
flowchart TD
    Q["GET /api/tasks?…"] --> B["[FromQuery]<br/>TaskFilterParams"]
    B --> F["Filters<br/>search, isCompleted<br/>bonus: dates"]
    F --> C["Count"]
    C --> S["Whitelisted sort<br/>unknown → default"]
    S --> P["Skip / Take<br/>pageSize ≤ 100"]
    P --> R["PagedResult&lt;TaskItem&gt;"]
```

---

## 19. Before Next Session

**Next: Session 13, API Documentation & Swagger**

Session 13 documents your API with **Swagger**: it shows your `TaskFilterParams` as form fields, and `Asp.Versioning.Mvc.ApiExplorer` (§5.1) gives you **one page per version**.

> ℹ️ The deck names **Swashbuckle**. Since .NET 9, new projects use Microsoft's own **`Microsoft.AspNetCore.OpenApi`** instead (no UI built in). Check with the instructor which one Session 13 uses.

**To do:**

- [ ] Finish both labs ([§15](#15-lab-session-11-evolve-a-usercontroller-from-v1-to-v2), [§16](#16-lab-session-12-paginated-task-list-endpoint)) and both assignments ([§17](#17-assignment-session-11-versioned-task-api), [§18](#18-assignment-session-12-composable-task-list)), and push them.
- [ ] Every error (wrong version, bad `isCompleted`, bad cursor) is a ProblemDetails ([Session 10](../Session10/dotnet-backend-session-10-notes.md)).

**Think about:**

1. You add an optional field `priority` to the task response. Do you need v2?
2. A client calls `/api/v1/tasks` after you removed v1. What does it get?
3. Your feed shows the same post twice while scrolling. Why, and what's the fix?
4. A client sends `?pageSize=500`. What should happen?
5. Why must `Count()` run before `Skip`/`Take`?
6. Why is `?sortBy=passwordHash` dangerous with reflection-based sorting, even though the field is never returned?

<details>
<summary>Answers</summary>

1. **No.** Adding an optional field isn't breaking (§3.3).
2. **404**: no route matches any more (§5.5). That's why you announce a `Sunset` date first (§6.2).
3. **Offset paging with live data**: a new post shifted everything by one (§8.3). Use **cursor** paging for feeds (§10).
4. The server **caps** it at 100, or rejects it with 400 (§9.1).
5. So `totalCount` counts the **whole filtered set**, not just this page (§9.3, §11.5).
6. The sort order reveals information about a hidden field, and a string sent into SQL is an injection risk (§11.4).

</details>

---

## 20. Links

| Topic | Link |
|---|---|
| Asp.Versioning — documentation | <https://github.com/dotnet/aspnet-api-versioning/wiki> |
| Asp.Versioning — version policies (deprecation, sunset) | <https://github.com/dotnet/aspnet-api-versioning/wiki/Version-Policies> |
| RFC 9745: The Deprecation HTTP header | <https://www.rfc-editor.org/rfc/rfc9745> |
| RFC 8594: The Sunset HTTP header | <https://www.rfc-editor.org/rfc/rfc8594> |
| Stripe: API versioning | <https://docs.stripe.com/api/versioning> |
| EF Core: Pagination (offset vs keyset) | <https://learn.microsoft.com/ef/core/querying/pagination> |
| Model binding (`[FromQuery]`) | <https://learn.microsoft.com/aspnet/core/mvc/models/model-binding> |
| Expression trees (`Expression<Func<…>>`) | <https://learn.microsoft.com/dotnet/csharp/advanced-topics/expression-trees/> |
| OWASP: SQL injection prevention | <https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html> |
| Postman: send parameters | <https://learning.postman.com/docs/sending-requests/create-requests/parameters/> |
