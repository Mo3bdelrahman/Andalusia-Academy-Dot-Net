# Session 09 — Lab Notes: Fix the Broken API & ProductsController

> **Course:** Backend Development with .NET — Andalusia Academy
> **Goes with:** [Session 09 study notes](../dotnet-backend-session-09-notes.md) · **Source deck:** <https://seifmansour.com/courses/dotnet-backend/9>
> This file walks you through the **in-session lab** and the **take-home assignment**. It gives you the broken code, the tests that expose each bug, the structure and hints, **but not the fixed code**: that's your job.

> ℹ️ Everything here targets **.NET 10** (`net10.0`). Look at [`Session09.HttpMethods`](../Demo/Session09.HttpMethods/Controllers/TasksController.cs) and [`Session09.CommonMistakes`](../Demo/Session09.CommonMistakes/Controllers/RightController.cs) if you get stuck, but try on your own first.

---

## Contents

- [Before you start](#before-you-start)
- [Part 1 — In-session lab: Fix the Broken API](#part-1--in-session-lab-fix-the-broken-api)
- [Part 2 — Take-home assignment: ProductsController](#part-2--take-home-assignment-productscontroller)
- [Troubleshooting](#troubleshooting)

---

## Before you start

| You need | Check |
|---|---|
| .NET 10 SDK | `dotnet --version` prints `10.0.x` |
| Your Session 08 work (a controller-based Web API) | It runs and `GET /api/tasks` returns 200 |
| Postman, or a `.http` file | [Session 02 §5](../../Session02/dotnet-backend-session-02-notes.md#5-postman--api-testing) |

```bash
git switch -c feature/session-09-status-codes
```

---

## Part 1 — In-session lab: Fix the Broken API

**Time on the agenda:** 25 minutes. Find and fix the **five bugs** in the controller below.

| Bug | Description |
|---|---|
| **1** | A GET endpoint that **modifies data** on the server |
| **2** | A POST returning **200** instead of **201** |
| **3** | A DELETE returning **200 with a body** instead of **204** |
| **4** | A GET by id that returns **`null`** instead of **404** |
| **5** | A validation failure returning **500** manually — should be **400** |

### Step 1 — Set up a project for the broken code

Use a new project so you don't break your Session 08 work:

```bash
dotnet new webapi -n BrokenApi --use-controllers
```

Delete the WeatherForecast sample ([Session 08 §3.5](../../Session08/dotnet-backend-session-08-notes.md#35-delete-the-sample)). Then add this entity — it's what the deck's code expects:

```csharp
// Models/TaskItem.cs
namespace BrokenApi.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsComplete { get; set; }
}
```

> ℹ️ The deck's lab code uses **`IsComplete`**; Session 08's entity uses **`IsCompleted`**. Keep `IsComplete` here so the deck's code compiles as it is.

### Step 2 — Paste the broken controller

This is the deck's code, with the class around it and some data so it runs. **Paste it as it is. Don't fix anything yet.**

```csharp
// Controllers/TasksController.cs
using BrokenApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BrokenApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> _tasks =
    [
        new() { Id = 1, Title = "Read the deck" },
        new() { Id = 2, Title = "Fix the API" },
    ];

    // Bug 1: GET that modifies data
    [HttpGet("complete/{id}")]
    public IActionResult MarkComplete(int id)
    {
        var task = _tasks.First(t => t.Id == id);
        task.IsComplete = true; // side effect!
        return Ok(task);
    }

    // Bug 2: POST returning 200
    [HttpPost]
    public IActionResult Create(TaskItem task)
    {
        _tasks.Add(task);
        return Ok(task); // should be Created(...)
    }

    // Bug 3: DELETE returning body
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var task = _tasks.First(t => t.Id == id);
        _tasks.Remove(task);
        return Ok(task); // should be NoContent()
    }

    // Bug 4: Missing 404
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        return Ok(task); // null if not found!
    }

    // Bug 5: Manual 500 for validation
    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem task)
    {
        if (string.IsNullOrEmpty(task.Title))
            return StatusCode(500, "Title required"); // should be 400
        return Ok(task);
    }
}
```

Run it: `dotnet build` should succeed, then `dotnet run`.

### Step 3 — Expose each bug with a request

Send these requests **before changing anything**. The "You'll see now" column is what we got when we ran the deck's code on .NET 10. Your job: make the **"Should be"** column true.

| # | Request | You'll see now | Should be | Bug |
|---|---|---|---|---|
| 1 | `GET /api/tasks/complete/1` — then `GET /api/tasks/1` | **200**, and task 1 is now `"isComplete": true` | A GET must **not** change anything | **1** |
| 2 | `POST /api/tasks` `{"title":"New task"}` | **200** | **201** + `Location` header | **2** |
| 3 | `DELETE /api/tasks/2` | **200** + the deleted task in the body | **204**, empty body | **3** |
| 4 | `GET /api/tasks/99` | **204 No Content** (yes, 204 — see the note) | **404** | **4** |
| 5 | `PUT /api/tasks/1` `{"title":""}` | **500** `Title required` (plain text) | **400** | **5** |

> ⚠️ **Bug 4 surprise:** the deck says this endpoint *"returns null"*. On ASP.NET Core, `Ok(null)` actually sends **204 No Content** with an empty body ([notes §5.6](../dotnet-backend-session-09-notes.md#56-aspnet-core-cheat-sheet)). Either way it's wrong: the client asked for something that doesn't exist.

```mermaid
flowchart TD
    B1["Bug 1<br/>GET changes data"] --> Q1["Which METHOD<br/>should change a field?"]
    B2["Bug 2<br/>POST → 200"] --> Q2["Which helper gives<br/>201 + Location?"]
    B3["Bug 3<br/>DELETE → 200 + body"] --> Q3["Which helper gives<br/>204, no body?"]
    B4["Bug 4<br/>missing id → 204"] --> Q4["What should happen<br/>when task is null?"]
    B5["Bug 5<br/>validation → 500"] --> Q5["Whose fault is<br/>an empty title?"]
```

### Step 4 — Fix them, one at a time

After each fix: rebuild, restart (or use `dotnet watch`), and send the same request again.

### Hints

| Bug | Hint (no code) |
|---|---|
| **1** | Marking a task complete **changes one field** of a task. Which method is for partial updates, and what should the URL look like ([notes §3.2](../dotnet-backend-session-09-notes.md#32-which-method-to-use), [§3.5](../dotnet-backend-session-09-notes.md#35-common-method-mistakes))? Remove the verb from the URL. |
| **2** | Two things are missing: the server should **assign the id**, and the response should be **201** with a `Location` pointing at `GetById` ([notes §5.2](../dotnet-backend-session-09-notes.md#52-2xx--success)). |
| **3** | Success with nothing to send back. One helper, no arguments. |
| **4** | Check the result **before** returning. Which helper means "doesn't exist"? |
| **5** | An empty title is the **client's** mistake → 4xx. Which one means "your input is invalid"? ([notes §5.3](../dotnet-backend-session-09-notes.md#53-4xx--client-errors)) |

### Bonus bug hunt

The deck lists five bugs. Running it shows a few more. Can you find and fix them?

| Try this | What happens | Question |
|---|---|---|
| `DELETE /api/tasks/99` | **500**, `InvalidOperationException: Sequence contains no matching element` | Which LINQ method throws when nothing matches? What should a missing id return? |
| `GET /api/tasks/complete/99` | **500**, same exception | Same question |
| `POST` the same body twice | two tasks with `"id": 0` | Who should pick the id? |
| `PUT /api/tasks/1` `{"title":"Changed"}`, then `GET /api/tasks/1` | PUT says 200, but task 1 **didn't change** | What does a PUT have to do besides return 200? |
| `PUT /api/tasks/99` `{"title":"x"}` | **200** | What should PUT return for an id that doesn't exist? |
| Send the same `DELETE /api/tasks/1` twice after your fix | The second one? | It must not be a 500 ([notes §4.2](../dotnet-backend-session-09-notes.md#42-idempotent)) |

### Done when

- [ ] Every row in the Step 3 table now matches the **"Should be"** column.
- [ ] No endpoint returns **500** for any id or any body you send.
- [ ] No GET changes data.
- [ ] `dotnet build` → **0 warnings, 0 errors**. Commit: `git commit -m "Fix status codes in TasksController"`.

---

## Part 2 — Take-home assignment: ProductsController

Build a **`ProductsController`** with in-memory storage and full HTTP method + status code compliance.

### Requirements

- [ ] `GET /api/products` returns **200** with the full list.
- [ ] `GET /api/products/{id}` returns **200** with the product, or **404** if not found.
- [ ] `POST /api/products` creates the product and returns **201** with the new resource in the body.
- [ ] `PUT /api/products/{id}` replaces the full product and returns **200**, or **404** if it does not exist.
- [ ] `DELETE /api/products/{id}` removes the product and returns **204** with no body.

### Acceptance criteria

- [ ] **No endpoint ever returns 200 when an error occurred.**
- [ ] The POST response body includes the newly created product **with its assigned id**.
- [ ] Test all endpoints in Postman and **verify the status code** on each response.

**Bonus:** add a **PATCH** endpoint that updates **only the `Name` field**. Return **400** if `Name` is empty or missing from the request body.

> ℹ️ The deck only names one field, `Name`. A sensible `Product` is `Id`, `Name`, `Price` (decimal) — add more if you like. Where you put the list (service or repository) is up to you; [Session 08's layers](../../Session08/dotnet-backend-session-08-notes.md#5-layered-architecture) are a good habit.

### Design it first

Fill in the outcomes before writing code. Every row is an `if` or a `return` in your controller:

| Method | URL | Success | Failure(s) |
|---|---|---|---|
| GET | `/api/products` | 200 + list | — |
| GET | `/api/products/{id}` | 200 + product | 404 |
| POST | `/api/products` | 201 + product with id (+ `Location`) | 400 (invalid body) |
| PUT | `/api/products/{id}` | 200 + replaced product | 404, 400 |
| DELETE | `/api/products/{id}` | 204, no body | 404 |
| PATCH *(bonus)* | `/api/products/{id}` | 200 + updated product | 400 (name empty/missing), 404 |

```mermaid
flowchart TD
    REQ["request"] --> M{"method"}
    M -->|"GET {id}"| G{"exists?"}
    G -->|"no"| N1["404"]
    G -->|"yes"| O1["200"]
    M -->|"POST"| P{"valid?"}
    P -->|"no"| B1["400"]
    P -->|"yes"| C1["201 + id"]
    M -->|"PUT {id}"| U{"exists?"}
    U -->|"no"| N2["404"]
    U -->|"yes"| O2["200"]
    M -->|"DELETE {id}"| D{"existed?"}
    D -->|"no"| N3["404"]
    D -->|"yes"| E["204"]
```

### Skeletons

```csharp
// Models/Product.cs
public class Product
{
    // TODO: Id (int), Name (string, default string.Empty), Price (decimal)
}

// Models/ProductNamePatch.cs  (bonus)
public class ProductNamePatch
{
    // TODO: one property, Name — nullable, so "missing from the body" arrives as null
}

// Controllers/ProductsController.cs
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // TODO: storage (a static List<Product>, or an injected IProductService)

    // TODO: [HttpGet]                 GetAll   → 200
    // TODO: [HttpGet("{id:int}")]     GetById  → 200 / 404
    // TODO: [HttpPost]                Create   → 201 (server assigns the id)
    // TODO: [HttpPut("{id:int}")]     Replace  → 200 / 404 — copy EVERY field
    // TODO: [HttpDelete("{id:int}")]  Delete   → 204 / 404
    // BONUS: [HttpPatch("{id:int}")]  UpdateName → 200 / 400 / 404 — change ONLY Name
}
```

### Hints

| Requirement | Hint |
|---|---|
| Find by id | `FirstOrDefault` + a null check. **Not** `First` (that's a 500 waiting to happen). |
| 201 with the body | `CreatedAtAction(nameof(GetById), new { id = … }, product)` — the third argument is the body ([notes §5.2](../dotnet-backend-session-09-notes.md#52-2xx--success)) |
| Assigned id | The server picks it (`Max(p => p.Id) + 1`); ignore any `id` the client sends |
| PUT = replace | Copy **every** field from the body onto the stored product. Use the **id from the URL**, not the body ([notes §3.4](../dotnet-backend-session-09-notes.md#34-put-vs-patch)) |
| DELETE | `RemoveAll(p => p.Id == id)` returns how many it removed: `0` means 404 |
| "No 200 on error" | Look for any `Ok(...)` that could receive `null`: `Ok(null)` is a **204**, also wrong ([notes §5.6](../dotnet-backend-session-09-notes.md#56-aspnet-core-cheat-sheet)) |
| Bonus: "missing" vs "empty" | A missing `name` arrives as `null`, an empty one as `""`. `string.IsNullOrWhiteSpace` covers both. |
| Bonus: automatic 400 | Alternatively put `[Required]` on `Name` in the patch class and let `[ApiController]` return the 400 for you ([notes §5.3](../dotnet-backend-session-09-notes.md#53-4xx--client-errors)) |

### Postman checklist

Create a collection **ProductsApi** with these requests **in this order**, and add a post-response test to each ([notes §7](../dotnet-backend-session-09-notes.md#7-testing-status-codes-in-postman)):

| # | Request | Body | Expected | Test to add |
|---|---|---|---|---|
| 1 | `GET /api/products` | — | **200** | `pm.response.to.have.status(200)` |
| 2 | `POST /api/products` | `{"name":"Keyboard","price":49.99}` | **201** | status 201; `pm.response.json().id` is a number; has `Location` |
| 3 | `GET /api/products/{{newId}}` | — | **200** | status 200 |
| 4 | `GET /api/products/9999` | — | **404** | status 404 |
| 5 | `PUT /api/products/{{newId}}` | `{"name":"Mechanical keyboard","price":89.99}` | **200** | status 200; `name` changed |
| 6 | `PUT /api/products/9999` | same | **404** | status 404 |
| 7 | `DELETE /api/products/{{newId}}` | — | **204** | status 204; `pm.response.text()` is `""` |
| 8 | `DELETE /api/products/{{newId}}` again | — | **404** | status 404 (not 500!) |
| 9 | Bonus: `PATCH /api/products/1` | `{"name":"Mouse"}` | **200** | only `name` changed |
| 10 | Bonus: `PATCH /api/products/1` | `{"name":""}` | **400** | status 400 |
| 11 | Bonus: `PATCH /api/products/1` | `{}` | **400** | status 400 |

In request 2's post-response script, save the id for the next requests:

```javascript
pm.collectionVariables.set("newId", pm.response.json().id);
```

Then **Run collection**: every test should be ✅.

```mermaid
flowchart LR
    A["Test 2:<br/>POST<br/>save newId"] --> B["Test 3:<br/>GET newId<br/>200"]
    B --> C["Test 5:<br/>PUT newId<br/>200"]
    C --> D["Test 7:<br/>DELETE newId<br/>204"]
    D --> E["Test 8:<br/>DELETE again<br/>404"]
```

### How to run it

- **Visual Studio 2026:** open the project, pick the **http** profile, **Ctrl+F5**; test with Postman or the `.http` file.
- **VS Code:** `dotnet run` (or `dotnet watch` to restart on save) in the project folder; **F5** → **C#** to debug.

---

## Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| **500** *Sequence contains no matching element* | `First(...)` with an id that doesn't exist | `FirstOrDefault(...)` + return 404 |
| **204** where you expected 404 | `Ok(x)` with `x == null` | Check for `null` first |
| **500** *No authenticationScheme was specified…* | You used `Forbid()` | Not needed in this lab; for a 403 use `StatusCode(403)` |
| **500** *No route matches the supplied values* | `CreatedAtAction(nameof(...))` names a missing action | `nameof(GetById)` |
| **405 Method Not Allowed** | No action for that method on that URL | Check `[HttpPut]`/`[HttpPatch]`/`[HttpDelete]` and the template |
| **415 Unsupported Media Type** | Body not sent as JSON | Postman: **Body → raw → JSON** |
| **400** you didn't write, with `"errors"` | `[ApiController]` validation, or a body/route type mismatch | Read the `errors` object in the response |
| `CS0234 … 'Status403Forbidden' does not exist in the namespace …` | Your project/namespace name ends in `StatusCodes` | Use `403` or the full name `Microsoft.AspNetCore.Http.StatusCodes` |
| POST creates items with `"id": 0` | The server doesn't assign the id | Assign it in the service/controller |
