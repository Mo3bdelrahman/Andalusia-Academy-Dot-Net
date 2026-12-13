# Sessions 11 & 12 — API Versioning · Pagination, Filtering & Sorting (Study Notes)

> **Course:** Backend Development with .NET — Andalusia Academy
> **Sessions:** 11 · Week 3 · 2 hours — and — 12 · Week 4 · 2.5 hours
> **Source decks:** Session 11 <https://seifmansour.com/courses/dotnet-backend/11> · Session 12 <https://seifmansour.com/courses/dotnet-backend/12>
> Two sessions about **growing an API without breaking it**. Session 11: change the **shape** of a response safely with **versions**. Session 12: return **big lists** safely with **pagination, filters and sorting**. Every collection endpoint you write from now on (and Swagger in Session 13) builds on both.

> ℹ️ **These notes use .NET 10 and C# 14, with Asp.Versioning 10.2.1.** Everything in the decks works on .NET 10, except where marked ⚠️ **Correction**. Newer things worth knowing are marked 🆕. Every code sample and every HTTP response here was run on ASP.NET Core 10 (runtime 10.0.16, built with SDK 11.0.100 targeting `net10.0`). Extra detail beyond the decks comes from the Asp.Versioning wiki, RFC 9745 / RFC 8594, and Microsoft Learn (see [Links](#20-links)).

> Diagrams are written in **Mermaid**. They render on GitHub, Azure DevOps Wiki, Notion, and in VS Code with the *Markdown Preview Mermaid Support* extension.

---

## Table of Contents

1. [Session Goals & Agenda](#1-session-goals--agenda)
2. [Before You Start](#2-before-you-start) · [Practice projects](#23-practice-projects-for-these-sessions)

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

**Session 11 — by the end you should be able to:**

- **Explain why API versioning is necessary** and when to introduce it.
- **Compare the three main versioning strategies** and choose the right one.
- **Implement URL-based versioning** in .NET using Asp.Versioning.
- **Mark endpoints as deprecated** and communicate that to consumers.

**Session 12 — by the end you should be able to:**

- **Implement offset-based and cursor-based pagination** in a .NET Web API.
- **Build reusable filter and sort query models** that compose together.
- **Return pagination metadata** correctly alongside response data.
- **Explain when cursor pagination is better** than offset pagination.
- **Cap and whitelist** user-supplied query parameters server-side to prevent abuse.

**The big idea of both:** your API is a **contract** with clients you don't control. Versions let the **shape** change without breaking them; pagination keeps the **size** of every response under control.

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

### 2.1 Running the demos

The same setup as [Session 10 §2](../Session10/dotnet-backend-session-10-notes.md#2-before-you-start): every demo is a **Web API** that keeps running until **Ctrl+C**; send requests from the project's **`.http` file** or **Postman**.

| Way | How |
|---|---|
| Visual Studio 2026 | Set as startup project → **http** profile → **Ctrl+F5** → open the `.http` file → **Send request** |
| VS Code / terminal | `dotnet run --project Session11.Versioning`, then **Send Request** in the `.http` file (REST Client extension) |
| curl | `curl -i http://localhost:5110/api/v1/users/1` (`-i` shows the headers: you need them this time) |

### 2.2 New this session

| What | Why it matters |
|---|---|
| **A NuGet package**: `Asp.Versioning.Mvc` (+ `.ApiExplorer`) | Your first third-party package in the course. `dotnet add package …` writes it into the `.csproj`; `dotnet build` downloads it. |
| **Response headers** | Versioning talks to clients through headers: `api-supported-versions`, `api-deprecated-versions`, `Deprecation`, `Sunset`. Read the **Headers** tab in Postman. |
| **Query strings** | Session 12 is all about `?page=2&pageSize=5&sortBy=title`. A `.http` file or Postman's **Params** tab builds them for you. |
| **Big JSON** | A page of 20 tasks is long. In Postman use **Pretty** view; with the REST Client, fold the `data` array. |

```bash
dotnet add package Asp.Versioning.Mvc
```

```bash
dotnet add package Asp.Versioning.Mvc.ApiExplorer
```

### 2.3 Practice projects for these sessions

Ready-made code is in this `Session11-12` folder, next to these notes (see [README.md](README.md)):

```text
Session11-12/
├── Demo/Session11-12.Demo.slnx                ← one project per topic
│   ├── Session11.Versioning                   §3–§6    Web API (port 5110): v1/v2 users, query + header versions, deprecation + sunset
│   ├── Session12.Pagination                   §8–§10   Web API (port 5111): PaginationParams, PagedResult<T>, the offset problem, cursor paging
│   ├── Session12.FilteringSorting             §11      Web API (port 5112): TaskFilterParams, search + filter + whitelisted sort + paging
│   └── Session12.CommonMistakes               §13      Web API (port 5113): /api/wrong/… next to /api/right/…
└── Lab/dotnet-backend-session-11-12-lab.md    ← both labs + both assignments (no solution code)
```

| | Visual Studio 2026 | VS Code |
|---|---|---|
| Open | **File → Open → Project/Solution** → `Demo\Session11-12.Demo.slnx` | `code Session11-12` |
| Pick a demo | Right-click the project → **Set as Startup Project** | In the `Demo` folder: `dotnet run --project Session12.Pagination` |
| Run | `Ctrl+F5` | the command above, or `F5` → **C#** to debug |
| Send requests | The project's `.http` file → **Send request** | Same, with the REST Client extension |

> ℹ️ **No Lab solution this time.** Both labs and both assignments are described step by step in [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md).

---

# Part A — Session 11: API Versioning

## 3. Why Versioning Exists

> ▶ **Run it:** `Session11.Versioning` in [`Demo`](Demo/Session11.Versioning/Program.cs) — `dotnet run --project Session11.Versioning`, then send the requests in `Session11.Versioning.http`.

**APIs are contracts.** Once a client uses your API, you **can't change the contract** without breaking that client. Versioning lets you evolve without leaving existing users behind.

### 3.1 The breaking change problem

A mobile app calls `GET /api/users/{id}` and reads `name`:

```json
{ "name": "Ahmed" }
```

A new client asks you to split `name` into `firstName` and `lastName`. **If you just rename the field, every existing app that reads `name` breaks**, and you can't force all users to update.

**With versioning**, both shapes live side by side:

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

**The backend can be deployed in minutes. Clients live on different timelines.**

| Client | Why it's slow to update |
|---|---|
| **Mobile apps** | App store review takes days, and some users **never** update |
| **Enterprise clients** | Quarterly or yearly releases, with formal testing before updating anything |
| **Partner integrations** | Maintained by other companies, with their own roadmaps |
| **Old SDKs and scripts** | Often never updated: they keep running as long as the API behaves the same |

**Key insight:** the backend can change instantly; clients can't. **This asymmetry is the reason versioning exists.**

### 3.3 Breaking vs non-breaking changes

> **"Never make breaking changes to an existing version. Create a new version instead."**

| Change | Breaking? | Why |
|---|---|---|
| **Add** a new optional field to a response | ✅ No | Old clients ignore fields they don't know |
| **Add** a new endpoint | ✅ No | Nobody calls it yet |
| **Add** a new optional query parameter (`?sortBy=`) | ✅ No | Absent = the old behaviour |
| **Remove** a field | ❌ Yes | Clients reading it get nothing |
| **Rename** a field (`name` → `firstName`) | ❌ Yes | Same as remove + add |
| **Change a field's type** (`"price": 750` → `"price": {…}`) | ❌ Yes | Parsing fails |
| **Add a required** field to a request | ❌ Yes | Old requests now get 400 |
| **Change a status code** (200 → 201) | ⚠️ Often | Clients that check for exactly 200 break |

```mermaid
flowchart TD
    C{"Could an existing<br/>client break?"} -->|"no: only<br/>additions"| SAME["Ship it in<br/>the same version"]
    C -->|"yes: remove, rename,<br/>retype, require"| NEW["New version<br/>v1 stays"]
    NEW --> DEP["Deprecate v1<br/>announce a sunset"]
```

---

## 4. The Three Versioning Strategies

> ▶ **Run it:** `Session11.Versioning` in [`Demo`](Demo/Session11.Versioning/Controllers/ProductsController.cs) — the users endpoints use the URL, the products endpoints use a query string or a header.

### 4.1 At a glance

| Strategy | Request | Pros | Cons | Used by |
|---|---|---|---|---|
| **URL path** ✅ recommended | `GET /api/v1/users` | Visible, easy to test in a browser or curl, works with every proxy and gateway | URL changes between versions; not "pure" REST | GitHub's older API, Twitter |
| **Query parameter** | `GET /api/users?api-version=1.0` | URL path stays clean; can default to a version | Easy to forget; some caches and proxies drop or ignore it; less discoverable | Microsoft Azure REST APIs |
| **Header** | `Api-Version: 1.0` | Cleanest URIs; favoured by REST purists | Invisible: can't test in a browser bar, harder to document | GitHub (`Accept: application/vnd.github.v3+json`, now `X-GitHub-Api-Version`), Stripe (`Stripe-Version`) |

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
GET /api/v1/users/42 HTTP/1.1
GET /api/v2/users/42 HTTP/1.1
```

| Advantages | Trade-offs |
|---|---|
| You always **see** which version is called | Strictly, a resource's URI should not change with its representation |
| Test it in a **browser** or with **curl** | The URL structure changes between versions |
| Works with **reverse proxies, load balancers, API gateways** | |
| The **most widely understood** by developers | |

**Course convention:** use **URL path versioning** with **integer** versions (`v1`, `v2`) in every session from now on. It's the most practical choice and what most employers expect.

### 4.3 Query string and header versioning in the demo

The demo's `ProductsController` has **no version in its URL**: two actions, one per version, chosen by `?api-version=` or the `Api-Version:` header:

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

| Request | Status | Body |
|---|---|---|
| `GET /api/products/7?api-version=1.0` | 200 | `{"id":7,"name":"Keyboard","price":750}` |
| `GET /api/products/7?api-version=2.0` | 200 | `{"id":7,"name":"Keyboard","price":{"amount":750,"currency":"EGP"},"version":"2.0"}` |
| `GET /api/products/7` + `Api-Version: 2.0` | 200 | the v2 body |
| `GET /api/products/7` (no version) | **400** | `"title":"Unspecified API version"`, `"code":"ApiVersionUnspecified"` |
| `GET /api/products/7?api-version=3.0` | **400** | `"title":"Unsupported API version"`, `"code":"UnsupportedApiVersion"` |
| `?api-version=1.0` **and** `Api-Version: 2.0` | **400** | `"title":"Ambiguous API version"`, `"code":"AmbiguousApiVersion"` |

**All version errors are ProblemDetails** ([Session 10 §4](../Session10/dotnet-backend-session-10-notes.md#4-the-problemdetails-standard)) because the demo calls `AddProblemDetails()`:

```json
{
  "type": "https://docs.api-versioning.org/problems#unsupported",
  "title": "Unsupported API version",
  "status": 400,
  "detail": "The HTTP resource that matches the request URI 'http://localhost:5110/api/products/7' does not support the API version '3.0'.",
  "code": "UnsupportedApiVersion",
  "traceId": "00-1eb37e7b4c3fb74a5da3d2a2273ea1cd-c664b2ab7577bd1d-00"
}
```

`ApiVersion version` as an action parameter gives you the version the client asked for.

### 4.4 Which one should I choose?

```mermaid
flowchart TD
    Q1{"Course project or<br/>most public APIs?"} -->|"yes"| URL["URL path<br/>/api/v1/…"]
    Q1 -->|"no"| Q2{"Must URLs never<br/>change?"}
    Q2 -->|"yes"| Q3{"Clients can easily<br/>set headers?"}
    Q3 -->|"yes"| HDR["Header<br/>Api-Version"]
    Q3 -->|"no"| QS["Query string<br/>?api-version="]
    Q2 -->|"no"| URL
```

> 🆕 You can accept **several** at once: `ApiVersionReader.Combine(new UrlSegmentApiVersionReader(), new QueryStringApiVersionReader("api-version"), new HeaderApiVersionReader("Api-Version"))`. The demo does this. If a request carries two **different** versions, it gets the 400 "Ambiguous API version" above.

---

## 5. Asp.Versioning Setup

> ▶ **Run it:** `Session11.Versioning` in [`Demo`](Demo/Session11.Versioning/Program.cs) — `dotnet run --project Session11.Versioning`.

### 5.1 Install the packages

| Package | What it gives you |
|---|---|
| `Asp.Versioning.Mvc` | `[ApiVersion]`, the `apiVersion` route constraint, version selection for controllers |
| `Asp.Versioning.Mvc.ApiExplorer` | Describes each version for **Swagger / OpenAPI** (needed in Session 13) |

```bash
dotnet add package Asp.Versioning.Mvc
```

```bash
dotnet add package Asp.Versioning.Mvc.ApiExplorer
```

> ℹ️ These packages **replaced** the old `Microsoft.AspNetCore.Mvc.Versioning`. A tutorial that uses the old name (or `services.AddApiVersioning()` from `Microsoft.AspNetCore.Mvc.Versioning`) is outdated. The current version is **10.2.1**, which matches .NET 10.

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
| `DefaultApiVersion` | The version used when a request doesn't say one (only with the next option) |
| `AssumeDefaultVersionWhenUnspecified` | Use the default instead of answering **400 Unspecified API version** |
| `ReportApiVersions` | Adds the `api-supported-versions` (and `api-deprecated-versions`) headers to every response |
| `GroupNameFormat = "'v'VVV"` | Names the Swagger groups `v1`, `v2` (Session 13) |
| `SubstituteApiVersionInUrl` | Swagger shows `/api/v1/users` instead of `/api/v{version}/users` |

> ⚠️ **Correction:** the deck's code works, but on .NET 10 with Asp.Versioning 10.2.1 it builds with **three analyzer warnings**:
> ```text
> warning AV0013: Call Services.AddApiVersioning().AddMvc() to version MVC (Core) controller-based APIs
> warning AV0015: Configure 'ApiVersioningOptions.ApiVersionReader = new UrlSegmentApiVersionReader();' to optimize performance
> warning AV0016: AssumeDefaultVersionWhenUnspecified = true is only necessary for existing APIs that do not have an explicit API version
> ```
> The demo's version builds with **0 warnings**:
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
> (The demo itself combines three readers for §4.3.)

> ⚠️ **`AssumeDefaultVersionWhenUnspecified` doesn't help URL versioning.** "Prevents a 400 for clients that omit the version" is true for **query string and header** versioning. With URL versioning, `GET /api/users/1` (no `v1` segment) **doesn't match any route at all**: we got **404** with or without the option. It's meant for **existing** APIs that had no version before (analyzer AV0016 says the same).

> 🆕 With **.NET 10's** `AddOpenApi()` in the same project, Asp.Versioning 10 asks for its own OpenAPI integration (warnings **AV0029/AV0030**). The demo leaves OpenAPI out; Session 13 sets up the documentation.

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

| Part | Meaning |
|---|---|
| `[ApiVersion("1.0")]` | This controller handles version 1.0 |
| `v{version:apiVersion}` | A **route constraint**: the segment after `v` is read as the API version |
| `{ id, name }` | **The v1 contract.** v1 clients depend on exactly this shape |

`v1` and `v1.0` are the **same** version: `GET /api/v1.0/users/1` returns the v1 body too.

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

**Both controllers live in the same project, with the same route template.** Asp.Versioning sends each request to the right one based on the URL segment.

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

With `ReportApiVersions = true` **and no version deprecated yet**, every response carries:

```text
api-supported-versions: 1.0, 2.0
```

> ℹ️ The deck shows `"createdAt": "2026-01-15T10:00:00Z"`. `DateTime.UtcNow` is serialized with **7 decimal places** (`…T19:30:47.7082231Z`) and the time is **now**, so your value will differ.

What wrong versions return (URL strategy):

| Request | Status | Why |
|---|---|---|
| `GET /api/v3/users/1` | **404** | No controller declares 3.0, so no route matches |
| `GET /api/vabc/users/1` | **400** `Invalid API version` | `abc` can't be read as a version |
| `GET /api/users/1` | **404** | The route needs the `v…` segment |

---

## 6. Deprecation & Real-World Conventions

> ▶ **Run it:** `Session11.Versioning` in [`Demo`](Demo/Session11.Versioning/Controllers/UsersV1Controller.cs) — the first two requests in `Session11.Versioning.http`. Look at the **response headers**.

When you release v2, v1 doesn't vanish: it enters a **deprecation period**. Deprecated = **still works, but please move**. Sunset = **the date it stops working**.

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

- The endpoint **still works**: deprecation is a warning, not a removal.
- Clients that read headers can detect it and tell their developers to migrate.
- **Never remove a version** without a deprecation period and a concrete sunset date announced **in advance**.

What you actually get with **only** `Deprecated = true` (we ran it):

```text
api-supported-versions: 2.0
api-deprecated-versions: 1.0
```

> ⚠️ **Correction:** the deck shows four headers after setting `Deprecated = true`:
> ```text
> api-supported-versions: 2.0
> api-deprecated-versions: 1.0
> Sunset: Sat, 01 Jan 2027 00:00:00 GMT
> Deprecation: true
> ```
> `Deprecated = true` alone produces **only the first two**. `Sunset` and `Deprecation` come from **policies** you configure (§6.2), and today's `Deprecation` header carries a **date**, not `true`.

> ⚠️ **A deprecated version leaves `api-supported-versions`.** Once v1 is deprecated, the header says `api-supported-versions: 2.0` (and v1 moves to `api-deprecated-versions`). So the Session 11 assignment's criterion "`api-supported-versions: 1.0, 2.0` on every response" **can't be true at the same time** as "v1 marked deprecated". Check with the instructor; [§17](#17-assignment-session-11-versioned-task-api) shows what to expect.

### 6.2 🆕 Sunset and Deprecation headers with policies

Asp.Versioning writes the standard headers for you when you describe the plan in `Program.cs`:

```csharp
builder.Services.AddApiVersioning(options =>
{
    // …
    // "Users" = the API name (see the ℹ️ below).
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

| Header | Standard | Meaning |
|---|---|---|
| `Deprecation: @1780272000` | **RFC 9745** (2025) | Deprecated **since** this moment (Unix seconds: 2026-06-01 00:00 UTC) |
| `Sunset: Fri, 01 Jan 2027 …` | **RFC 8594** | The version **stops working** on this date |
| `Link: <…>; rel="sunset"` / `rel="deprecation"` | RFC 8288 | Where to read the migration guide |
| `api-supported-versions` / `api-deprecated-versions` | Asp.Versioning | Which versions exist |

v2 responses don't get `Deprecation`/`Sunset`: the policies only apply to 1.0.

> ℹ️ **The API name.** Asp.Versioning groups controllers into one API by their **name**, and for `UsersV1Controller` it works that name out as **`UsersV`** (it strips only the number). So `Policies.Sunset("Users", 1.0)` matched **nothing** until we added `[ControllerName("Users")]` to both user controllers. Without a name, `Policies.Sunset(1.0)` applies to **every** API's v1, including the demo's products.

> ℹ️ The deck's assignment bonus asks for a **custom middleware** that writes `Sunset`. The policy above does the same in two lines; writing the middleware is still a good exercise in reading `HttpContext.GetRequestedApiVersion()`.

### 6.3 How long to keep old versions

There's no universal rule: it depends on **who** your clients are.

| Audience | Recommended minimum | Why |
|---|---|---|
| Startups / internal APIs | 3–6 months | Small teams, fast iteration, direct communication |
| Public APIs with mobile clients | 12–18 months | App store cycles and slow user updates |
| Enterprise / B2B | 2+ years | Annual releases and formal validation |

**Stripe's approach:** versions are **dates** (e.g. `2024-01-01`). Each API key is pinned to the version that was current when it was created, and Stripe keeps **every** past version working. No accidental breakage, at the cost of a lot of maintenance.

### 6.4 Version numbering conventions

| Convention | Example | Used by |
|---|---|---|
| **Integer** | `v1`, `v2`, `v3` | GitHub, Twitter, most public REST APIs |
| **Semantic (major.minor)** | `v1.0`, `v2.1` | Microsoft Azure REST APIs (often date-based, e.g. `2024-05-01`) |
| **Date-based** | `2024-01-01` | Stripe |

- **Only increment the major version on breaking changes**, not for every new endpoint or optional field.
- Minor bumps (`v1.1`) can signal **additions** without a breaking change.
- **Course convention:** integer URL versions: `v1`, `v2`, …

---

# Part B — Session 12: Pagination, Filtering & Sorting

## 7. Why Pagination Exists

An API that returns **every row** in one response will eventually crash the server, saturate the network, and break the client. **Pagination isn't an optimisation: it's a correctness requirement** once data grows beyond a few hundred rows.

| Cost of an unbounded list | What happens |
|---|---|
| **Server memory** | 1 million rows are loaded into a list **before the first byte is sent** |
| **Database load** | A query with no `LIMIT` reads every page of the table and competes with every other request |
| **Network** | A 50 MB JSON payload chokes mobile clients and slow connections |
| **Client crash** | Browsers and apps that render 100,000 items freeze or crash |
| **Timeouts** | Proxies, load balancers and clients kill long responses |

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

**Rule:** never return unbounded lists. **Every collection endpoint has a default page size and a server-enforced maximum.**

---

## 8. Offset vs Cursor Pagination

> ▶ **Run it:** `Session12.Pagination` in [`Demo`](Demo/Session12.Pagination/Services/TaskService.cs) — `dotnet run --project Session12.Pagination`, then send the requests in `Session12.Pagination.http` **from top to bottom**.

### 8.1 Side by side

| | **Offset** pagination | **Cursor** pagination |
|---|---|---|
| Request | `GET /api/tasks?page=2&pageSize=20` | `GET /api/tasks?cursor=eyJpZCI6MjB9&pageSize=20` |
| How it finds the page | "Skip `(page−1) × pageSize` rows" | "Rows after the one this cursor points to" |
| Jump to page 7 | ✅ Yes | ❌ No: only next (and sometimes previous) |
| Numbered page buttons | ✅ Natural | ❌ No page numbers |
| New/deleted rows between requests | ❌ Duplicates or skipped items | ✅ Stable |
| Deep pages (page 10,000) | ❌ Slow: the database still walks past every skipped row | ✅ Fast: an indexed `WHERE id < …` |
| Best for | Admin tables, dashboards, small task lists | Infinite scroll, feeds, transaction history |

**Course approach:** implement **offset** pagination. Cursor pagination is the production choice for feeds and any endpoint whose data changes often between page requests ([§10](#10--implementing-cursor-pagination) shows one).

### 8.2 Which one should I use?

```mermaid
flowchart TD
    Q1{"Users jump to<br/>page N?"} -->|"yes"| OFF["Offset<br/>page + pageSize"]
    Q1 -->|"no: next only"| Q2{"Data changes often<br/>while paging?"}
    Q2 -->|"yes: feed,<br/>transactions"| CUR["Cursor"]
    Q2 -->|"no"| Q3{"Very deep pages<br/>or huge tables?"}
    Q3 -->|"yes"| CUR
    Q3 -->|"no"| OFF
```

### 8.3 The offset instability problem

With offset pagination, the page boundary is calculated **at query time**. If a new item is inserted between the page 1 and page 2 requests, **every item after it shifts by one**.

The demo (newest first, 5 per page), run in order:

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

Deleting an item does the opposite: one item is **skipped** and never seen.

**Impact:** for most admin dashboards and task lists, this is acceptable. For a social feed or transaction history, **it's a serious bug**.

---

## 9. Implementing Offset Pagination

> ▶ **Run it:** `Session12.Pagination` in [`Demo`](Demo/Session12.Pagination/Models/PaginationParams.cs) — `dotnet run --project Session12.Pagination`.

Three pieces: a **`PaginationParams`** model for the input, a generic **`PagedResult<T>`** for the output, and **`Skip`/`Take`** in the service. Pagination logic stays **out of controllers**.

```mermaid
flowchart LR
    QS["?page=2&pageSize=5"] -->|"[FromQuery]"| PP["PaginationParams<br/>clamps values"]
    PP --> SV["Service<br/>Count, Skip, Take"]
    SV --> PR["PagedResult&lt;T&gt;<br/>data + metadata"]
    PR --> JSON["200 JSON"]
```

### 9.1 `PaginationParams`: never trust the client's page size

The deck's model:

```csharp
public class PaginationParams
{
    private const int MaxPageSize = 100;
    private int _pageSize = 20;
    public int Page { get; set; } = 1;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}
```

**Why cap on the server?** Without the cap, `?pageSize=1000000` bypasses all the protection pagination was meant to provide. The **setter** does it: model binding calls it, so the value is already capped **before your action runs**.

> ⚠️ **Correction:** the deck only checks the **top**. We sent zero and negative values to the deck's class (the demo keeps it under `/api/tasks/deck`):
>
> | Request | Result with the deck's class |
> |---|---|
> | `?pageSize=0` | `"data":[]`, `"totalPages": 2147483647`, `"hasNextPage": true`: a client following `hasNextPage` loops **forever** |
> | `?pageSize=-5` | `"totalPages": -9` |
> | `?page=0&pageSize=5` | Page 1's items, labelled `"page": 0` |
>
> (`2147483647` is `int.MaxValue`: `47 / 0.0` is infinity, and converting infinity to `int` saturates on .NET 9+.) **Clamp both ends:**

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

`GET /api/tasks?page=0&pageSize=0` now returns `"page": 1, "pageSize": 1, "totalPages": 47`.

> ℹ️ **Clamp or reject?** Clamping (silently fixing) is friendly; rejecting with **400** (`[Range(1, 100)]` on the property) is stricter and tells the client it made a mistake. The deck's rule says "reject or clamp"; both are fine, just be consistent.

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

**`TotalPages`, `HasNextPage` and `HasPreviousPage` are computed**: clients never calculate them themselves. It's **generic** (`<T>`, [Session 07](../Session07/dotnet-backend-session-07-notes.md)), so the same class pages tasks, users or anything else.

| Field | Meaning | Example (`page=2&pageSize=5`, 47 tasks) |
|---|---|---|
| `data` | The items on this page | 5 tasks: ids 42…38 |
| `page` | The current page number | `2` |
| `pageSize` | Items per page, **after** capping | `5` |
| `totalCount` | All items in the (filtered) set | `47` |
| `totalPages` | `ceil(47 / 5)` | `10` |
| `hasNextPage` | `2 < 10` | `true` |
| `hasPreviousPage` | `2 > 1` | `true` |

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

| Page | `Skip` | `Take` | Items (newest first, 47 tasks) |
|---|---|---|---|
| 1 | 0 | 5 | 47 46 45 44 43 |
| 2 | 5 | 5 | 42 41 40 39 38 |
| 10 | 45 | 5 | 2 1 |
| 99 | 490 | 5 | *(none)* |

**Count first, then Skip/Take**, so `totalCount` describes the whole set, not just this page. With EF Core (Session 14), `Skip`/`Take` become SQL `OFFSET … FETCH`/`LIMIT`.

### 9.4 🆕 Always sort before paging, and make the order unique

**Pages only make sense in a fixed order.** Without `OrderBy`, a database may return rows in **any** order, and the same row can appear on two pages. Sort first, and add a **tie-breaker** (usually the `Id`) so two rows with the same sort value keep a stable order:

```csharp
_tasks.AsQueryable().OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
```

### 9.5 What the response looks like

`GET /api/tasks?page=2&pageSize=5`:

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

**The deck's numbers (47 items, page 2 of 5 → 10 pages) match exactly.** Clients get both the data **and** enough metadata to draw "Previous / 2 of 10 / Next" without a second request.

```mermaid
flowchart LR
    R["Response"] --> D["data<br/>this page"]
    R --> M["metadata"]
    M --> N1["page, pageSize"]
    M --> N2["totalCount, totalPages"]
    M --> N3["hasNextPage<br/>hasPreviousPage"]
    N3 --> UI["Previous / Next<br/>buttons"]
```

---

## 10. 🆕 Implementing Cursor Pagination

> ▶ **Run it:** `Session12.Pagination` in [`Demo`](Demo/Session12.Pagination/Services/TaskService.cs) — the "Cursor pagination" requests at the end of `Session12.Pagination.http` (**restart the API first**).

The deck explains cursor pagination but implements only offset. Here's a small, complete version, so you can **see** the difference.

### 10.1 How it works

Instead of "skip N rows", the client says "**give me the rows after the last one I saw**":

| Offset | Cursor (also called **keyset** or **seek** pagination) |
|---|---|
| `SKIP 5 TAKE 5` | `WHERE id < 43 TAKE 5` |
| The database counts past every skipped row | The database jumps straight to `id < 43` with an index |
| A new row shifts everything | A new row (id 48) is **above** 43: page 2 doesn't change |

### 10.2 The cursor

The cursor is the **last id** of the page, wrapped as `{"id":43}` and **base64-encoded** (`eyJpZCI6NDN9`). To the client it's an **opaque** string: it just sends it back. That lets you change what's inside later (e.g. add `createdAt`) without breaking clients.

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

The demo repeats the instability experiment with cursors:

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

- **No `totalCount`, no page numbers**: counting the whole table is exactly the cost cursor pagination avoids.
- The **"take one extra"** trick tells you whether there's a next page without a count.
- The cursor **must match the sort**: here, newest first by `Id`. Sorting by another field needs that field in the cursor too (e.g. `{"createdAt":…,"id":…}`).
- A broken cursor is the **client's** mistake → **400**, not 500 (Session 10).

---

## 11. Filtering & Sorting

> ▶ **Run it:** `Session12.FilteringSorting` in [`Demo`](Demo/Session12.FilteringSorting/Services/TaskService.cs) — `dotnet run --project Session12.FilteringSorting`, then send the requests in `Session12.FilteringSorting.http`.

**Query parameters are the REST way to narrow and order a collection.** One composable model that **inherits** from `PaginationParams` keeps it small, and every combination works without duplicated code.

### 11.1 Filtering conventions

```text
GET /api/tasks?isCompleted=true
GET /api/tasks?search=meeting
GET /api/tasks?createdAfter=2026-01-01
GET /api/tasks?createdBefore=2026-03-01
GET /api/tasks?search=meeting&isCompleted=false
```

- Each filter narrows the result on its own; **all filters combine with AND**.
- **Nullable filters mean "no filter" when absent.** Never default them to a value that silently excludes results (`bool isCompleted` defaults to `false`: [§13](#13-common-mistakes), mistake 10).
- Adding a new **optional** filter is a **non-breaking** change ([§3.3](#33-breaking-vs-non-breaking-changes)): old clients don't send it and get the same results.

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

**Inheriting from `PaginationParams`** means one model covers page, size, filters and sorting: the controller binds it from the query string **in one step**, and the page-size cap still applies.

```mermaid
flowchart TD
    PP["PaginationParams<br/>Page, PageSize"] --> TF["TaskFilterParams<br/>Search, IsCompleted<br/>SortBy, Order"]
    TF --> UF["UserFilterParams<br/>Role, IsActive…"]
```

> ℹ️ The deck's model on slide 16 also has `CreatedAfter` and `CreatedBefore`, but its service (slide 14) never uses them. They're the **bonus** of the [Session 12 assignment](#18-assignment-session-12-composable-task-list), so the demo leaves them out.

### 11.3 Applying filters in the service

```csharp
var query = _tasks.AsQueryable();

if (!string.IsNullOrWhiteSpace(filters.Search))
    query = query.Where(t => t.Title.Contains(filters.Search, StringComparison.OrdinalIgnoreCase));

if (filters.IsCompleted.HasValue)
    query = query.Where(t => t.IsCompleted == filters.IsCompleted.Value);
```

Each `if` adds one `Where` **only when the client sent that filter**. `IQueryable` builds the query step by step; nothing runs until `Count()` or `ToList()`.

| Request (47 tasks) | `totalCount` |
|---|---|
| `/api/tasks` | 47 |
| `/api/tasks?isCompleted=true` | 15 |
| `/api/tasks?search=MEETING` | 18 (case doesn't matter) |
| `/api/tasks?search=meeting&isCompleted=false` | 12 |
| `/api/tasks?isCompleted=yes` | **400**: `"The value 'yes' is not valid for IsCompleted."` |

> ℹ️ `Contains(…, StringComparison.OrdinalIgnoreCase)` works on an in-memory list. **EF Core can't translate it to SQL** (Session 14): there you'll use `EF.Functions.Like(t.Title, $"%{search}%")` or rely on the database's case-insensitive collation.

### 11.4 Sorting: always a whitelist

**Convention:** `?sortBy=createdAt&order=desc`

- `sortBy`: the field to sort on — **must be whitelisted**.
- `order`: `asc` or `desc` (default `asc`).

> **Security:** never pass `sortBy` straight into an `ORDER BY` (or into reflection). It's an **injection vector**, and it lets clients sort by **hidden** fields (the demo leaks a hidden note that way: [§13](#13-common-mistakes)). **Compare against an explicit dictionary of allowed names.**

The deck's whitelist:

```csharp
var allowedSort =
    new Dictionary<string, Func<TaskItem, object>>
    {
        ["title"]       = t => t.Title,
        ["createdAt"]   = t => t.CreatedAt,
        ["isCompleted"] = t => t.IsCompleted
    };
if (allowedSort.TryGetValue(filters.SortBy ?? "createdAt", out var keySelector))
{
    query = filters.Order == "desc"
        ? query.OrderByDescending(keySelector)
        : query.OrderBy(keySelector);
}
```

> ⚠️ **Correction: it doesn't compile** inside the slide-14 service, where `query` is an `IQueryable<TaskItem>`:
> ```text
> error CS0266: Cannot implicitly convert type 'System.Linq.IOrderedEnumerable<TaskItem>'
> to 'System.Linq.IQueryable<TaskItem>'. An explicit conversion exists (are you missing a cast?)
> ```
> A `Func<…>` makes LINQ switch to the in-memory `Enumerable.OrderBy`. Use **`Expression<Func<TaskItem, object>>`**: it keeps the query an `IQueryable` (and lets EF Core turn it into SQL later).

> ⚠️ **Correction: unknown values don't fall back.** With the deck's code (after the fix above) we sent:
>
> | Request | What happened |
> |---|---|
> | `?sortBy=priority` (unknown) | `TryGetValue` fails → **no sorting at all**: items come back in storage order |
> | `?sortBy=Title` (capital T) | Same: dictionary keys are **case-sensitive** by default |
> | `?order=DESC` | Sorted **ascending**: `== "desc"` is case-sensitive |
>
> The deck's summary says unknown keys are "silently defaulted or rejected", and the assignment says they must fall back to the default sort. The demo does that:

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

> ℹ️ **Strings sort character by character.** `?search=meeting&sortBy=title` returns `Client meeting prep #23, #31, #47, #7, …`: `"#7"` comes **after** `"#47"` because `'4' < '7'`. That's correct string order, not a bug.

> ℹ️ The alternative to falling back is **rejecting**: return **400** with a ValidationProblemDetails listing the allowed values. It tells the client about its typo instead of hiding it.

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

| If you… | You get |
|---|---|
| Count **after** paging | `totalCount` = the page size (5), `hasNextPage: false` |
| Sort **after** paging | Only the current page is sorted |
| Filter **after** paging | Pages with fewer items than `pageSize`, wrong totals |

### 11.6 A thin controller

```csharp
[HttpGet]
public IActionResult GetAll([FromQuery] TaskFilterParams filters) =>
    Ok(service.GetAll(filters));
```

- `[FromQuery]` binds **every** query string key into `TaskFilterParams` at once (names are case-insensitive: `?pagesize=5` works).
- Model binding runs the setters, so the **cap is applied before the action runs**.
- The service does all filtering, sorting and paging; the controller returns the `PagedResult<T>` as it is.

The deck's combined example, `?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title`:

```text
"data": ids 23, 31, 47, 7, 20     (all "…meeting…", all not completed, sorted by title)
"page": 1, "pageSize": 5, "totalCount": 12, "totalPages": 3, "hasNextPage": true, "hasPreviousPage": false
```

### 11.7 Four rules to leave with

> **"Never trust the client's page size. Never pass sort fields to ORDER BY directly. Always return metadata alongside data."**

1. **Never return unbounded lists** — every collection endpoint has a default page size enforced on the server.
2. **Cap `pageSize` server-side** — reject or clamp any value above the maximum (and below 1); never trust the client.
3. **Whitelist sort fields** — never pass user input to `ORDER BY`; compare against an explicit dictionary of allowed keys.
4. **Return metadata alongside data** — `totalCount`, `totalPages`, `hasNextPage` and `hasPreviousPage` belong in every paged response.

---

# Both sessions

## 12. Debugging Versioning & Paging

| Symptom | Where to look | Visual Studio 2026 | VS Code |
|---|---|---|---|
| 404 on `/api/v2/…` | `[ApiVersion("2.0")]` on the controller, `v{version:apiVersion}` in the route | Hover the attributes | Same |
| 400 "Unspecified API version" | No version sent to a query/header-versioned endpoint | Read the ProblemDetails `code` | Same |
| No `Deprecation`/`Sunset` header | Policies configured? API name right (`[ControllerName]`)? | Response **Headers** in the `.http` result | REST Client shows headers |
| Wrong page contents | Breakpoint after `Skip`/`Take`; inspect `query` | **F9**, then hover `data` | Same |
| `totalCount` too small | Is `Count()` **before** `Skip`? | **Watch** `totalCount` | Same |
| A filter is ignored | The query name matches the property? Is it `null` in the model? | Breakpoint on the action → **Locals** → `filters` | **Variables** panel |
| `pageSize` not capped | The setter: put a breakpoint **inside** it | **F9** on `set =>` | Same |
| Sort seems random | Unknown/miscased `sortBy`? Missing tie-breaker? | **Watch** `filters.SortBy` | Same |

> **Try it:** in `Session12.FilteringSorting`, put a breakpoint on the `return new PagedResult…` line. Send `?search=meeting&isCompleted=false&pageSize=5&sortBy=title`. Look at `totalCount` (12) and `data` (5 items) in **Locals**, then step back up to the controller and see the same object go out as JSON.

> ℹ️ Hovering an `IQueryable` before `ToList()` shows "Expanding the Results View will enumerate the IEnumerable": it runs the query **in the debugger**. That's fine for a list in memory; with EF Core (Session 14) it sends real SQL.

Docs: [Debug ASP.NET Core (VS)](https://learn.microsoft.com/visualstudio/debugger/how-to-enable-debugging-for-aspnet-applications) · [Debugging C# in VS Code](https://code.visualstudio.com/docs/csharp/debugging)

---

## 13. Common Mistakes

> ▶ **Run it:** `Session12.CommonMistakes` in [`Demo`](Demo/Session12.CommonMistakes/Controllers/WrongController.cs) — `dotnet run --project Session12.CommonMistakes` (Web API, port 5113) and its `.http` file. Every ❌ request has a ✅ twin. The versioning mistakes are visible in `Session11.Versioning.http`.

**Versioning (Session 11)**

| # | Mistake | What goes wrong | Do this instead |
|---|---|---|---|
| 1 | Renaming or removing a field in an existing version | Every client reading it breaks | A new version; v1 keeps its shape |
| 2 | Removing v1 the day v2 ships | Clients that haven't migrated get **404** | Deprecate, announce a sunset date, then remove |
| 3 | Expecting `Deprecated = true` to send `Sunset`/`Deprecation` | Only `api-deprecated-versions` appears | `options.Policies.Deprecate(…)` / `.Sunset(…)` (§6.2) |
| 4 | Relying on `AssumeDefaultVersionWhenUnspecified` with URL versions | `/api/users/1` is still **404** | Always put the version in the URL |
| 5 | Forgetting `.AddMvc()` | Analyzer warning AV0013 | `AddApiVersioning(...).AddMvc()` |
| 6 | Policy name `"Users"` for `UsersV1Controller` | Matches nothing (the name is `UsersV`) | `[ControllerName("Users")]` (§6.2) |
| 7 | Old package `Microsoft.AspNetCore.Mvc.Versioning` | Unmaintained, not for .NET 10 | `Asp.Versioning.Mvc` |

**Pagination, filtering and sorting (Session 12)** — what the demo returns:

| # | Mistake | What goes wrong | Do this instead |
|---|---|---|---|
| 8 | Returning the whole table | `GET /api/wrong/tasks` → all 47 (imagine 1,000,000) | A default page size: `GET /api/right/tasks` → 20 + metadata |
| 9 | No maximum page size | `?pageSize=1000000` → everything | Clamp in the setter → `"pageSize": 100` |
| 10 | `bool isCompleted` instead of `bool?` | No parameter = `false`: **32 of 47** counted, completed tasks silently hidden | `bool?`: no parameter = no filter → 47 |
| 11 | Counting **after** `Skip`/`Take` | `"totalCount": 5, "totalPages": 1, "hasNextPage": false` | Count first → `47`, `10`, `true` |
| 12 | Sorting **after** `Skip`/`Take` | "Newest first" → ids **5,4,3,2,1** | Sort first → **47,46,45,44,43** |
| 13 | Sorting by any property name (reflection / string into `ORDER BY`) | `?sortBy=Priority` → **500**; `?sortBy=InternalNote` puts task 13 first: its **hidden** note isn't empty | A whitelist dictionary |
| 14 | Only an upper limit on `pageSize` (the deck's class) | `?pageSize=0` → `totalPages: 2147483647`, `hasNextPage: true` forever | `Math.Clamp(value, 1, 100)` (§9.1) |
| 15 | `Func<…>` sort selectors on an `IQueryable` | **CS0266** | `Expression<Func<…>>` (§11.4) |
| 16 | Case-sensitive `sortBy`/`order` checks | `?sortBy=Title` or `?order=DESC` silently ignored | `StringComparer.OrdinalIgnoreCase` |
| 17 | No tie-breaker in the sort | Rows with equal values can swap between pages (databases) | `.ThenBy(t => t.Id)` |

---

## 14. Summary

**Session 11**

- **APIs are contracts**: once consumed, they can't change without breaking clients that can't update instantly.
- **Three strategies**: URL path, query parameter, header. **URL path** (`/api/v1/…`) is the most practical and the course convention.
- **Asp.Versioning** (`Asp.Versioning.Mvc`) does the routing: `[ApiVersion]`, `v{version:apiVersion}`, `.AddMvc()`. Errors come back as ProblemDetails.
- **Breaking vs non-breaking**: adding optional fields is safe; removing, renaming, retyping or requiring fields needs a **new version**.
- **Deprecate before you remove**: `Deprecated = true` + 🆕 **policies** for the `Deprecation` (RFC 9745) and `Sunset` (RFC 8594) headers.
- **Integer versions** (`v1`, `v2`) are the default: simple, clear, universally understood.

**Session 12**

- **Pagination is mandatory**: unbounded lists are a correctness and performance failure waiting to happen.
- **Offset** (`page`, `pageSize`) is simple and supports page numbers; **cursor** is stable with live data and fast on deep pages.
- **`PaginationParams`** enforces the limits in one place: ⚠️ clamp **both ends** (1 … 100).
- **`PagedResult<T>`** standardises the response: `data` + `page`, `pageSize`, `totalCount`, `totalPages`, `hasNextPage`, `hasPreviousPage`.
- **`TaskFilterParams : PaginationParams`**: one model binds paging, filters and sorting with `[FromQuery]`. Nullable filters = "no filter".
- **Whitelist sort fields** with `Expression<Func<…>>`, case-insensitively, with a default and a tie-breaker. **Filter → count → sort → page.**

---

## 15. Lab (Session 11): Evolve a UserController from v1 to v2

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md#part-1--session-11-lab-evolve-a-usercontroller-from-v1-to-v2) — steps, skeletons, a Postman test table and hints. There is **no solution project**.

Starting from a v1 `UserController` that returns `{ "id": 1, "name": "Ahmed Hassan" }`, add versioning so v1 and v2 coexist (30 minutes on the agenda):

1. Install `Asp.Versioning.Mvc` and `Asp.Versioning.Mvc.ApiExplorer` via `dotnet add package`.
2. Add `AddApiVersioning` config to `Program.cs` with default version 1.0.
3. Create `UsersV1Controller` and `UsersV2Controller` with the correct `[ApiVersion]` attributes.
4. The v2 response must include: `id`, `firstName`, `lastName`, **`email`**, `createdAt`.
5. Verify in Postman: `GET /api/v1/users/1` still returns the old shape; `GET /api/v2/users/1` returns the new shape.
6. **Stretch goal:** add `Deprecated = true` to `[ApiVersion("1.0")]` and verify the `api-deprecated-versions` header appears.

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

Enhance `GET /api/tasks` to support pagination, filtering and sorting. All parameters must compose together (35 minutes on the agenda):

1. Create `PaginationParams` with `page`, `pageSize` (default 20, max 100 enforced in the setter).
2. Create `PagedResult<T>` with `data`, `page`, `pageSize`, `totalCount`, and computed `totalPages` / `hasNextPage` / `hasPreviousPage`.
3. Create `TaskFilterParams : PaginationParams` adding `Search`, `IsCompleted`, `SortBy` and `Order`.
4. Update `TaskService.GetAll` to apply filters, whitelist-sort, then `Skip`/`Take`, and return a `PagedResult`.
5. Update the controller to accept `[FromQuery] TaskFilterParams filters` and return the paged result.
6. In Postman: verify `?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title` returns correct metadata and data.

```mermaid
flowchart LR
    M["Models/<br/>3 classes"] --> S["TaskService.GetAll<br/>filter, count, sort, page"]
    S --> C["Controller<br/>[FromQuery]"]
    C --> T["Postman<br/>combined query"]
```

---

## 17. Assignment (Session 11): Versioned Task API

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md#part-3--session-11-assignment-versioned-task-api). No solution code is given.

Add URL-based versioning to your Task API and introduce a v2 with a breaking response change.

**What to build:**

- [ ] Install `Asp.Versioning.Mvc` and configure it in `Program.cs` with default version 1.0.
- [ ] Create `TasksV1Controller` — returns tasks with `id`, `title`, `isCompleted`.
- [ ] Create `TasksV2Controller` — returns tasks with `id`, `title`, `status` (string: `"pending"` / `"in-progress"` / `"completed"`), `dueDate`, `createdAt`.
- [ ] Mark v1 as deprecated using `Deprecated = true`.

**Acceptance criteria:**

- [ ] `GET /api/v1/tasks` returns the old shape and includes `api-deprecated-versions: 1.0` in the response headers.
- [ ] `GET /api/v2/tasks` returns the new shape with the `status` field.
- [ ] Both versions work simultaneously — neither breaks the other.
- [ ] Response headers include `api-supported-versions: 1.0, 2.0` on every response.

> ℹ️ With v1 deprecated, you'll see `api-supported-versions: 2.0` **and** `api-deprecated-versions: 1.0` (§6.1): together they list both versions. Check with the instructor which one they expect.

**Bonus:** add a custom middleware that injects a `Sunset` header (set to one year from today) whenever the requested version is flagged as deprecated.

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

> 📄 **Full walkthrough:** [`Lab/dotnet-backend-session-11-12-lab.md`](Lab/dotnet-backend-session-11-12-lab.md#part-4--session-12-assignment-composable-task-list). No solution code is given.

Extend the Task API with a fully composable paginated, filtered and sorted GET endpoint.

**What to build:**

- [ ] Create `PaginationParams`, `PagedResult<T>` and `TaskFilterParams` in a `Models/` folder.
- [ ] Update `TaskService.GetAll` to accept `TaskFilterParams` and return a `PagedResult<TaskItem>`.
- [ ] Whitelist sort fields using a dictionary — reject (or default) any unknown `sortBy` value.
- [ ] Update the controller action to bind the params with `[FromQuery]` and return the paged result.

**Acceptance criteria:**

- [ ] The response always includes `totalCount`, `totalPages`, `hasNextPage` and `hasPreviousPage`.
- [ ] `pageSize` is capped at 100 regardless of what the client sends.
- [ ] `?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title` returns correct results and correct metadata.
- [ ] Passing an unknown `sortBy` value does not crash — it falls back to the default sort.

**Bonus:** add `CreatedAfter` and `CreatedBefore` date range filters to `TaskFilterParams` and apply them in the service. Verify that a date range combined with search and pagination still returns the correct `totalCount`.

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

- Document your query parameters so consumers don't have to read the source code.
- Add **Swagger UI** to the project and annotate endpoints with **XML comments** and **response type attributes**.
- Swagger discovers your `TaskFilterParams` query parameters automatically and shows them as form fields.
- `Asp.Versioning.Mvc.ApiExplorer` (installed in §5.1) gives you **one Swagger page per API version**.

> ℹ️ The deck names **Swashbuckle**. Since **.NET 9**, the `webapi` template no longer includes Swashbuckle: it uses Microsoft's own **`Microsoft.AspNetCore.OpenApi`** (`AddOpenApi()` / `MapOpenApi()`, the lines in every demo's `Program.cs`), which produces the OpenAPI document but **no UI**. Swashbuckle still works as a package. Check with the instructor which one Session 13 uses.

**To do:**

- [ ] Finish both labs ([§15](#15-lab-session-11-evolve-a-usercontroller-from-v1-to-v2), [§16](#16-lab-session-12-paginated-task-list-endpoint)) and both assignments ([§17](#17-assignment-session-11-versioned-task-api), [§18](#18-assignment-session-12-composable-task-list)), and push them.
- [ ] Your Task API has working **v1 and v2** endpoints, v1 deprecated, `api-deprecated-versions` confirmed in Postman.
- [ ] **All combinations** of filtering, sorting and paging work together and the metadata is correct.
- [ ] Every error (wrong version, bad `isCompleted`, bad cursor) is a ProblemDetails ([Session 10](../Session10/dotnet-backend-session-10-notes.md)).

**Think about:**

1. You add a new optional field `priority` to the task response. Do you need v2?
2. A client calls `/api/v1/tasks` after v1's sunset date and you've removed it. What does it get?
3. Your feed shows the same post twice while scrolling. What's the likely cause, and the fix?
4. A client sends `?pageSize=500`. What should happen?
5. Why must `Count()` run before `Skip`/`Take`?
6. Why is `?sortBy=passwordHash` dangerous if you sort with reflection, even though the field is never returned?

<details>
<summary>Answers</summary>

1. **No.** Adding an optional field is non-breaking: old clients ignore it (§3.3).
2. **404**: no controller declares v1 any more, so no route matches (§5.5). That's why you announce the sunset date in advance with the `Sunset` header (§6.2).
3. **Offset pagination with live data**: a new post shifted everything down by one, so the next page repeats the last item (§8.3). Use **cursor** pagination for feeds (§10).
4. The server **caps** it at 100 (or rejects it with 400): never trust the client's page size (§9.1).
5. So `totalCount` counts the **whole filtered set**, not just the items on this page (§9.3, §11.5).
6. Sorting by it reveals its **order**: a client can learn things about a field it can't see (the demo leaks a hidden note this way), and a string passed into SQL is an injection risk (§11.4, §13).

</details>

---

## 20. Links

**API versioning**

| Topic | Link |
|---|---|
| Asp.Versioning — documentation | <https://github.com/dotnet/aspnet-api-versioning/wiki> |
| Asp.Versioning — version policies (deprecation, sunset) | <https://github.com/dotnet/aspnet-api-versioning/wiki/Version-Policies> |
| Asp.Versioning — deprecating a service version | <https://github.com/dotnet/aspnet-api-versioning/wiki/Deprecating-a-Service-Version> |
| Asp.Versioning — analyzer diagnostics (AV0013, AV0015, AV0016…) | <https://dotnet.github.io/aspnet-api-versioning/diagnostic/av0013.html> |
| `Asp.Versioning.Mvc` on NuGet | <https://www.nuget.org/packages/Asp.Versioning.Mvc> |
| RFC 9745: The Deprecation HTTP Response Header Field | <https://www.rfc-editor.org/rfc/rfc9745> |
| RFC 8594: The Sunset HTTP Header Field | <https://www.rfc-editor.org/rfc/rfc8594> |
| Microsoft REST API Guidelines (versioning) | <https://github.com/microsoft/api-guidelines/blob/vNext/azure/Guidelines.md#api-versioning> |
| Stripe: API versioning | <https://docs.stripe.com/api/versioning> |
| GitHub REST API versions | <https://docs.github.com/rest/about-the-rest-api/api-versions> |

**Pagination, filtering, sorting**

| Topic | Link |
|---|---|
| EF Core: Pagination (offset vs keyset) | <https://learn.microsoft.com/ef/core/querying/pagination> |
| Model binding (`[FromQuery]`, complex types) | <https://learn.microsoft.com/aspnet/core/mvc/models/model-binding> |
| `Queryable.Skip` / `Take` | <https://learn.microsoft.com/dotnet/api/system.linq.queryable.skip> |
| Expression trees (`Expression<Func<…>>`) | <https://learn.microsoft.com/dotnet/csharp/advanced-topics/expression-trees/> |
| `Math.Clamp` | <https://learn.microsoft.com/dotnet/api/system.math.clamp> |
| OWASP: SQL injection prevention | <https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html> |

**Testing and debugging**

| Topic | Link |
|---|---|
| `.http` files in Visual Studio | <https://learn.microsoft.com/aspnet/core/test/http-files> |
| Postman: send parameters and body data | <https://learning.postman.com/docs/sending-requests/create-requests/parameters/> |
| Debug ASP.NET Core (VS) | <https://learn.microsoft.com/visualstudio/debugger/how-to-enable-debugging-for-aspnet-applications> |
| Debugging C# in VS Code | <https://code.visualstudio.com/docs/csharp/debugging> |
