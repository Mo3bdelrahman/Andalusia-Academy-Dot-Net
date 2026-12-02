# Session 06 — OOP II: Polymorphism, Abstraction & Interfaces (Study Notes)

> **Course:** Backend Development with .NET — Andalusia Academy
> **Session:** 06 · Week 3 · 2 hours
> **Source deck:** <https://seifmansour.com/courses/dotnet-backend/6>
> **Abstract classes** and **interfaces** let code depend on *what* something can do instead of *which class* it is. ASP.NET Core's dependency injection (from Session 08) is built on interfaces, so this session underpins every service and repository in the API.

> ℹ️ **These notes use .NET 10 and C# 14.** Everything in the deck works on .NET 10, except where marked ⚠️ **Correction**. Newer syntax you can also use is marked 🆕. Every code sample here was run on the .NET 10 SDK (10.0.404).

> Diagrams are written in **Mermaid**. They render on GitHub, Azure DevOps Wiki, Notion, and in VS Code with the *Markdown Preview Mermaid Support* extension.

---

## Table of Contents

1. [Session Goals & Agenda](#1-session-goals--agenda)
2. [Before You Start](#2-before-you-start) · [Practice projects](#23-practice-projects-for-this-session)
3. [Polymorphism](#3-polymorphism)
4. [Abstract Classes](#4-abstract-classes)
5. [Interfaces](#5-interfaces)
6. [Abstract Class vs Interface](#6-abstract-class-vs-interface)
7. [Common .NET Interfaces](#7-common-net-interfaces)
8. [Debugging Abstractions](#8-debugging-abstractions)
9. [Common Mistakes](#9-common-mistakes)
10. [Summary](#10-summary)
11. [Lab: IPrintable](#11-lab-iprintable)
12. [Assignment: Shape Rendering System](#12-assignment-shape-rendering-system)
13. [Before Next Session](#13-before-next-session)
14. [Links](#14-links)

---

## 1. Session Goals & Agenda

By the end of the session you should be able to:

- Explain and apply **both forms of polymorphism**.
- Define and use **abstract classes**.
- Define and implement **interfaces**.
- **Choose** between an abstract class and an interface for a given design problem.

**Where this fits:** [Session 05](../Session05/dotnet-backend-session-05-notes.md#1-session-goals--agenda) covered encapsulation, inheritance and the start of polymorphism. This session finishes polymorphism and adds the fourth OOP idea, **abstraction**: showing only what matters and hiding the rest.

```mermaid
flowchart LR
    P["§3 Polymorphism<br/>one call, many forms"] --> A["§4 Abstract classes<br/>partial blueprint"]
    A --> I["§5 Interfaces<br/>pure contract"]
    I --> C["§6 Which one?<br/>IS-A vs CAN-DO"]
    C --> N["§7 .NET interfaces<br/>Sort, using, foreach"]
```

| Time | Topic | Type | Duration |
|---|---|---|---|
| 0:00 | Polymorphism | Theory + Demo | 20 min |
| 0:20 | Abstract classes | Theory + Demo | 20 min |
| 0:40 | Interfaces | Theory + Demo | 25 min |
| 1:05 | Break | — | 5 min |
| 1:10 | Abstract class vs interface | Discussion + Demo | 20 min |
| 1:30 | Common .NET interfaces | Theory + Demo | 15 min |
| 1:45 | Lab | Lab | 15 min |

---

## 2. Before You Start

### 2.1 Running the code

Same setup as before ([Session 03 §2](../Session03/dotnet-backend-session-03-notes.md#2-running-c-code-vs-2026-vs-code-or-one-file)):

| Way | How |
|---|---|
| 🆕 One file | Save as `test.cs`, then `dotnet run test.cs`. Put classes and interfaces **after** the top-level code. |
| Visual Studio 2026 | Console App (.NET 10), `Ctrl+F5` |
| VS Code | `dotnet new console -n Session06`, then `dotnet run` in the terminal |

### 2.2 Folders by feature, and the `I` prefix

The deck puts its files in folders named after what they do: `Notifications/`, `Services/`, `IO/`. Same rule as [Session 05 §2.2](../Session05/dotnet-backend-session-05-notes.md#22-one-class-per-file-in-a-models-folder): **one type per file**, named after the type, with a namespace that matches the folder.

```text
Session06.Interfaces/
├── Program.cs                     ← the only file with top-level code
├── Payments/
│   ├── IPaymentProcessor.cs       ← interface: name starts with I
│   ├── StripeProcessor.cs
│   └── PayPalProcessor.cs
└── Services/
    └── CheckoutService.cs
```

- **Interface names start with `I`**: `IPaymentProcessor`, `IDisposable`, `IEnumerable<T>`. The compiler doesn't require it, but every .NET developer expects it.
- In Visual Studio 2026: right-click the folder → **Add → New Item… → Interface**. In VS Code: create `IPaymentProcessor.cs` by hand and type `public interface IPaymentProcessor { }`.

> ⚠️ **Correction:** two slides label their code with a file name (`Services/CheckoutService.cs`, `IO/FileWriter.cs`) but put top-level calls such as `Checkout(new StripeProcessor(), 99.99m);` in that file. Only **one** file per project may hold top-level code. A second one gives `error CS8802: Only one compilation unit can have top-level statements.` Put the method in a class (`public static class CheckoutService`) and make the calls from `Program.cs`, as the demo does.

### 2.3 Practice projects for this session

Ready-made code for every topic is in this `Session06` folder, next to these notes (see [README.md](README.md)). There are **two separate solutions**:

```text
Session06/
├── Demo/Session06.Demo.slnx              ← one console project per topic, with short comments
│   ├── Session06.Polymorphism            §3
│   ├── Session06.AbstractClasses         §4
│   ├── Session06.Interfaces              §5
│   ├── Session06.AbstractVsInterface     §6
│   ├── Session06.CommonInterfaces        §7
│   └── Session06.CommonMistakes          §9
└── Lab/Session06.Lab.slnx                ← starters with TODOs and hints
    ├── Session06.Lab                     §11  IPrintable (in-session lab)
    └── Session06.Assignment              §12  Shape rendering system (assignment)
```

| | Visual Studio 2026 | VS Code |
|---|---|---|
| Open | **File → Open → Project/Solution** → `Session06.Demo.slnx` | `code Session06` |
| Pick a demo | Right-click the project → **Set as Startup Project** | In the `Demo` folder: `dotnet run --project Session06.Interfaces` |
| Run | `Ctrl+F5` | the command above, or `F5` → **C#** to debug |
| Lab | Open `Session06.Lab.slnx` → pick `Session06.Lab` or `Session06.Assignment` → `Ctrl+F5` | In the `Lab` folder: `dotnet run --project Session06.Lab` |

None of this session's programs read keyboard input, so they all run with F5 in VS Code too.

---

## 3. Polymorphism

> ▶ **Run it:** `Session06.Polymorphism` in [`Demo`](Demo/Session06.Polymorphism/Program.cs) — `dotnet run --project Session06.Polymorphism`

**Polymorphism** means "many forms": **the same call behaves differently depending on the type it acts on.** C# has two kinds, decided at two different moments.

### 3.1 Two forms of polymorphism

| | Compile-time polymorphism | Runtime polymorphism |
|---|---|---|
| Feature | Method **overloading** | Method **overriding** (`virtual` / `override`) |
| Who decides | The **compiler**, from the argument types | The **runtime**, from the object's real type |
| When | While building | While running |
| Covered in | [Session 04 §3.3](../Session04/dotnet-backend-session-04-notes.md#33-overloading) | [Session 05 §8](../Session05/dotnet-backend-session-05-notes.md#8-virtual--override) |

```mermaid
flowchart LR
    subgraph CT["Compile time: overloading"]
        direction TB
        C1["Formatter.Show(5)"] --> C2{"compiler:<br/>argument type?"}
        C2 -->|"int"| C3["Show(int)"]
        C2 -->|"string"| C4["Show(string)"]
    end
    subgraph RT["Run time: overriding"]
        direction TB
        R1["s.Area()"] --> R2{"runtime:<br/>real object?"}
        R2 -->|"Circle"| R3["Circle.Area()"]
        R2 -->|"Rectangle"| R4["Rectangle.Area()"]
    end
    CT ~~~ RT
```

```csharp
// Overloading: one name, different parameter types
public static class Formatter
{
    public static string Show(int value) => $"int    → {value}";
    public static string Show(double value) => $"double → {value:F2}";
    public static string Show(string value) => $"string → \"{value}\"";
}

Console.WriteLine(Formatter.Show(5));      // int    → 5
Console.WriteLine(Formatter.Show(2.5));    // double → 2.50
Console.WriteLine(Formatter.Show("hi"));   // string → "hi"
```

- **Overloading is resolved by the compiler. Overriding is resolved by the runtime**, which is why it's called *runtime* polymorphism.
- Runtime polymorphism is the more powerful one: it lets **one loop process a collection of mixed types**.

### 3.2 Runtime polymorphism in action

```csharp
Shape[] shapes = { new Circle(5), new Rectangle(3, 4) };

foreach (Shape s in shapes)
{
    Console.WriteLine(s.Area());   // correct override called at runtime
}
// 78.53981633974483
// 12
```

**The variable type is `Shape`, but the object decides which `Area()` runs.**

```mermaid
flowchart LR
    subgraph ARR["Shape[] shapes"]
        direction TB
        S0["[0] = ref"]
        S1["[1] = ref"]
    end
    subgraph HEAP["Objects on the heap"]
        direction TB
        O0["Circle<br/>Radius = 5"]
        O1["Rectangle<br/>3 x 4"]
    end
    S0 --> O0
    S1 --> O1
    O0 -->|"s.Area()"| A0["Circle.Area()<br/>78.54"]
    O1 -->|"s.Area()"| A1["Rectangle.Area()<br/>12"]
```

The demo prints with `:F2` so the long `double` is easier to read: `Circle Area() = 78.54`.

**How does the runtime find the right method?** (simplified) Every object carries a hidden pointer to its class's **method table**: a list saying which code runs for each `virtual` method. A call like `s.Area()` follows the **object's** pointer, so the variable type doesn't matter.

```mermaid
flowchart LR
    subgraph OBJS["Objects on the heap"]
        direction TB
        O1["Circle object<br/>Radius = 5"]
        O2["Rectangle object<br/>3 x 4"]
    end
    subgraph TABLES["One method table per class"]
        direction TB
        T1["Circle's table<br/>Area → Circle.Area<br/>ToString → object.ToString"]
        T2["Rectangle's table<br/>Area → Rectangle.Area<br/>ToString → object.ToString"]
    end
    O1 -->|"type pointer"| T1
    O2 -->|"type pointer"| T2
```

`Circle` doesn't override `ToString()`, so its table points to the version inherited from `object`. A method that isn't `virtual` skips the table: the compiler picks it from the variable type.

### 3.3 Type checking with `is`

Through a `Shape` variable you can only use what `Shape` has. `shape.Radius` doesn't compile, even when the object really is a `Circle`:

```text
error CS1061: 'Shape' does not contain a definition for 'Radius' and no accessible extension method 'Radius' accepting a first argument of type 'Shape' could be found
```

**The variable is a window onto the object:** the compiler only lets you use what the **variable's type** shows, even though the whole `Circle` is in memory.

```mermaid
flowchart LR
    subgraph VAR["What the compiler sees"]
        direction TB
        V["Shape s<br/>allowed: Area()"]
    end
    subgraph OBJ["What is on the heap"]
        direction TB
        O["Circle object<br/>Radius = 5<br/>Area(): π r²"]
    end
    V -->|"points to"| O
    V -.->|"s.Radius"| X["❌ CS1061<br/>Shape has no Radius"]
```

**`is` checks the real type of the object.** With a variable name after the type (a **pattern**), it also converts it for you in one step:

```csharp
Shape shape = new Circle(5);

Console.WriteLine(shape is Shape);       // True
Console.WriteLine(shape is Circle);      // True
Console.WriteLine(shape is Rectangle);   // False

if (shape is Circle c)                   // check + convert in one step
{
    Console.WriteLine($"Radius: {c.Radius}");   // Radius: 5
}
```

```mermaid
flowchart LR
    S["shape<br/>(a Shape variable)"] --> Q{"shape is Circle c?"}
    Q -->|"Yes"| Y["c is a Circle variable<br/>c.Radius works ✅"]
    Q -->|"No"| N["skip the block<br/>no exception"]
```

- `c` can only be used where the check is known to be true (inside the `if`).
- `x is null` / `x is not null` are the null checks from [Session 04 §5.5](../Session04/dotnet-backend-session-04-notes.md#55-null-checks); same keyword.

### 3.4 Safe casting with `as`

Converting **up** the hierarchy (to a base type) is called **upcasting**; converting **down** (to a derived type) is **downcasting**. Only downcasting can fail.

| Term | Meaning | In the example |
|---|---|---|
| **Upcast** | Derived → base. Implicit, always works | `Shape s = new Circle(5);` |
| **Downcast** | Base → derived. Explicit, may fail | `(Circle)s`, `s as Circle`, `s is Circle c` |

```mermaid
flowchart LR
    subgraph UP["Upcast: implicit"]
        direction TB
        U1["Circle circle"] -->|"always works"| U2["Shape s = circle;<br/>no cast needed"]
    end
    subgraph DOWN["Downcast: explicit"]
        direction TB
        D1["Shape s"] -->|"may fail"| D2["(Circle)s<br/>s as Circle<br/>s is Circle c"]
    end
    UP ~~~ DOWN
```

| Way to convert | When it works | When it fails |
|---|---|---|
| Cast: `(Rectangle)shape` | a `Rectangle` | ❌ throws `InvalidCastException` |
| `shape as Rectangle` | a `Rectangle` | returns `null`, never throws |
| `shape is Rectangle r` | `true`, and `r` is set | `false` |

```csharp
Circle? circle = shape as Circle;         // a Circle
Rectangle? rect = shape as Rectangle;     // null: no exception

if (circle != null)
{
    Console.WriteLine(circle.Radius);     // 5
}

Rectangle r = (Rectangle)shape;
// InvalidCastException: Unable to cast object of type '...Circle' to type '...Rectangle'.
```

```mermaid
flowchart TD
    START["shape holds a Circle"] --> CAST["(Rectangle)shape"]
    START --> AS["shape as Rectangle"]
    START --> IS["shape is Rectangle r"]
    CAST --> E["❌ InvalidCastException"]
    AS --> NUL["null<br/>check before use"]
    IS --> F["false<br/>block skipped"]
```

- **Prefer the `is` pattern**: it checks and converts in one readable step. Use `as` when you need the variable later and will check for `null` yourself.
- `as` only works with types that can be `null`: `o as int` gives `error CS0077: The as operator must be used with a reference type or nullable type ('int' is a non-nullable value type)`.
- The result of `as` is nullable (`Circle?`). Using it without a check gives warning CS8602, and a `NullReferenceException` if it really is `null`.

**Which one should I use?**

```mermaid
flowchart TD
    Q1{"Need a member of<br/>the derived type?"} -->|"No"| N["keep the base variable<br/>call virtual methods"]
    Q1 -->|"Yes"| Q2{"Could it be<br/>another type?"}
    Q2 -->|"Yes"| P["if (s is Circle c)<br/>✅ default choice"]
    Q2 -->|"No, guaranteed"| CA["(Circle)s<br/>throws if wrong"]
    P -.->|"need it later"| AS["Circle? c = s as Circle;<br/>then check null"]
```

### 3.5 🆕 Switching on the type

A `switch` expression ([Session 03 §5.4](../Session03/dotnet-backend-session-03-notes.md#54-switch-expression-c-8-returns-a-value)) can test types too. Each arm is an `is` pattern:

```csharp
string text = s switch
{
    Circle ci => $"circle, radius {ci.Radius}",
    Rectangle { Width: var w, Height: var h } when w == h => $"square, side {w}",
    Rectangle re => $"rectangle {re.Width} x {re.Height}",
    null => "nothing (null)",
    _ => "some other shape"
};
// circle, radius 1
// square, side 2
// rectangle 2 x 5
// some other shape
// nothing (null)
```

```mermaid
flowchart LR
    S["s"] --> Q{"what is s?"}
    Q -->|"Circle"| A["circle, radius …"]
    Q -->|"square Rectangle"| B["square, side …"]
    Q -->|"Rectangle"| C["rectangle w x h"]
    Q -->|"null"| D["nothing"]
    Q -->|"anything else"| E["_ : other shape"]
```

- Arms are checked **top to bottom**, so the "square" arm comes before the general `Rectangle` arm.
- **Don't overuse it:** if you're switching on types to call a different method for each one, a `virtual` method is usually the better design ([§3.2](#32-runtime-polymorphism-in-action)). Type tests are for code that can't change the classes.

---

## 4. Abstract Classes

> ▶ **Run it:** `Session06.AbstractClasses` in [`Demo`](Demo/Session06.AbstractClasses/Program.cs) — `dotnet run --project Session06.AbstractClasses`

### 4.1 What and why

**An abstract class exists only to be a base class: you can't create it with `new`.** It says what every derived class **must** do, and shares the code they all have in common.

Real-world idea: you can send an **email** or an **SMS**, but you can't send "a notification" in general. "Notification" is a real idea, but it's **incomplete** until you pick a channel.

```mermaid
flowchart TD
    N["abstract Notification<br/>Recipient, Message<br/>Log() + abstract Send()"] --> E["EmailNotification<br/>override Send()"]
    N --> S["SmsNotification<br/>override Send()"]
    N --> P["PushNotification<br/>override Send()"]
    X["❌ new Notification(...)"] -.->|"CS0144"| N
```

```csharp
var n = new Notification("bob@example.com", "Hi");
// error CS0144: Cannot create an instance of the abstract type or interface 'Notification'

Notification n = new EmailNotification("bob@example.com", "Hi");   // ✅ a derived object
```

- Mark the class with **`abstract`**: the compiler then blocks `new` on it.
- It models an **IS-A** relationship ([Session 05 §7.1](../Session05/dotnet-backend-session-05-notes.md#71-the-is-a-relationship)) where the base type is **incomplete on its own**.
- You can still have **variables** of the abstract type: `Notification n = new EmailNotification(...)`.

### 4.2 Abstract members vs concrete members

| Term | Meaning | In the example |
|---|---|---|
| **Abstract class** | A class marked `abstract`: no `new`, only a base | `public abstract class Notification` |
| **Abstract member** | Declared with **no body**; every non-abstract derived class **must** override it | `public abstract void Send();` |
| **Concrete member** | A normal member with a body, shared by all derived classes | `public void Log() { ... }` |
| **Concrete class** | A normal class you can create with `new` | `EmailNotification` |

```mermaid
flowchart LR
    subgraph AB["abstract Notification"]
        direction TB
        L["Log()<br/>concrete: has a body"]
        SND["Send()<br/>abstract: no body"]
    end
    subgraph EM["EmailNotification"]
        direction TB
        L2["Log()<br/>inherited as is"]
        S2["Send()<br/>its own override"]
    end
    L -->|"inherited"| L2
    SND -->|"must override"| S2
```

An abstract class is still a class. Besides abstract members it can have **fields, properties, constructors and normal methods**, just like any class.

**From "no code" to "all code":** an abstract class sits between an interface ([§5](#5-interfaces)) and a normal class.

```mermaid
flowchart LR
    I["interface<br/>no code<br/>only signatures"] -->|"add shared code"| A["abstract class<br/>some code<br/>+ abstract members"]
    A -->|"fill every gap"| C["concrete class<br/>all code<br/>new allowed ✅"]
```

### 4.3 The `Notification` example

```csharp
// Notifications/Notification.cs
public abstract class Notification
{
    public string Recipient { get; set; }
    public string Message { get; set; }

    public Notification(string recipient, string message)
    {
        Recipient = recipient;
        Message = message;
    }

    // No body — derived classes must provide this
    public abstract void Send();

    // Shared logic — available to all derived classes
    public void Log()
    {
        Console.WriteLine($"[LOG] Sending to {Recipient}: {Message}");
    }
}
```

```csharp
// Notifications/EmailNotification.cs
public class EmailNotification : Notification
{
    public EmailNotification(string recipient, string message) : base(recipient, message) { }

    public override void Send() => Console.WriteLine($"Email to {Recipient}: {Message}");
}

// Notifications/SmsNotification.cs
public class SmsNotification : Notification
{
    public SmsNotification(string recipient, string message) : base(recipient, message) { }

    public override void Send() => Console.WriteLine($"SMS to {Recipient}: {Message}");
}
```

**Both classes must implement `Send()`, and the compiler enforces it. They inherit `Log()` for free.** A class that forgets:

```text
public class FaxNotification : Notification { /* no Send() */ }
error CS0534: 'FaxNotification' does not implement inherited abstract member 'Notification.Send()'
```

The demo adds two small extras:

- an **abstract property**, `public abstract string Channel { get; }`, that each class overrides (`=> "Email"`). Properties can be abstract too.
- a **`protected`** constructor instead of `public`. Only derived classes can call it anyway (through `: base(...)`), so `protected` says that clearly.

### 4.4 Using abstract classes

```csharp
List<Notification> queue = new List<Notification>
{
    new EmailNotification("alice@example.com", "Welcome!"),
    new SmsNotification("+1234567890", "Your code: 9876")
};

foreach (var n in queue)
{
    n.Log();    // concrete — shared method runs for both
    n.Send();   // abstract — polymorphic dispatch to the correct override
}
// [LOG] Sending to alice@example.com: Welcome!
// Email to alice@example.com: Welcome!
// [LOG] Sending to +1234567890: Your code: 9876
// SMS to +1234567890: Your code: 9876
```

```mermaid
flowchart LR
    LOOP["foreach n in queue"] --> LOG["n.Log()"]
    LOG --> SHARED["Notification.Log()<br/>same for all"]
    LOOP --> SEND["n.Send()"]
    SEND --> Q{"real object?"}
    Q -->|"Email"| E["EmailNotification.Send()"]
    Q -->|"SMS"| S["SmsNotification.Send()"]
```

**The loop doesn't need to know which kind of notification it has.**

### 4.5 Adding a new type

Add `PushNotification : Notification` in a new file. **The loop doesn't change**: it just works with the new type.

```csharp
// 🆕 Collection expression (C# 12): [ ... ] builds the list; .. copies another list in
List<Notification> all = [.. queue, new PushNotification("Sara", "Build passed ✅")];

foreach (var item in all)
{
    item.Send();
}
// Email to alice@example.com: Welcome!
// SMS to +1234567890: Your code: 9876
// Push to Sara's phone: Build passed ✅
```

**Rules (each one checked by the compiler):**

| Rule | Error if broken |
|---|---|
| No `new` on an abstract class | `CS0144: Cannot create an instance of the abstract type or interface 'Notification'` |
| Every abstract member must be overridden | `CS0534: 'FaxNotification' does not implement inherited abstract member 'Notification.Send()'` |
| Abstract members only in abstract classes | `CS0513: 'Normal.M()' is abstract but it is contained in non-abstract type 'Normal'` |
| An abstract member has no body | `CS0500: 'A2.M()' cannot declare a body because it is marked abstract` |
| Abstract members can't be `private` | `CS0621: 'Base2.M()': virtual or abstract members cannot be private` |
| An abstract class can't be `sealed` | `CS0418: 'SA': an abstract type cannot be sealed or static` |

| `virtual` method | `abstract` method |
|---|---|
| Has a body (a default) | No body |
| Derived classes **may** override it | Derived classes **must** override it |
| Allowed in any (non-sealed) class | Only in an `abstract` class |

---

## 5. Interfaces

> ▶ **Run it:** `Session06.Interfaces` in [`Demo`](Demo/Session06.Interfaces/Program.cs) — `dotnet run --project Session06.Interfaces`

### 5.1 A contract

**An interface is a contract: a list of members that any class implementing it must provide.** It says *what* can be done, never *how*.

Real-world idea: a **wall socket**. The socket defines the shape of the plug and the voltage. A lamp, a laptop charger and a kettle all fit, although they're completely different devices. The socket doesn't care what's plugged in.

```mermaid
flowchart LR
    subgraph REAL["Real world"]
        direction TB
        SOCK["Wall socket<br/>plug shape + voltage"]
        LAMP["Lamp"] -->|"fits"| SOCK
        KET["Kettle"] -->|"fits"| SOCK
    end
    subgraph CODE["C#"]
        direction TB
        IPP["IPaymentProcessor<br/>ProcessPayment, Refund"]
        ST["StripeProcessor"] -->|"implements"| IPP
        PP["PayPalProcessor"] -->|"implements"| IPP
    end
    REAL ~~~ CODE
```

- Declared with the **`interface`** keyword; the name starts with **`I`**.
- Holds **member signatures** only: no instance fields, no constructors, no instance state.
- A class that implements it must provide **all** its members, and they must be **`public`**.
- **A class can implement many interfaces**, which gets around C#'s one-base-class limit ([Session 05 §7.3](../Session05/dotnet-backend-session-05-notes.md#73-what-a-derived-class-gets)).
- Callers work through the **interface type** and never depend on the concrete class.

### 5.2 Defining and implementing an interface

```csharp
// Payments/IPaymentProcessor.cs — the contract
public interface IPaymentProcessor
{
    bool ProcessPayment(decimal amount);
    void Refund(decimal amount);
    string ProviderName { get; }
}
```

```csharp
// Payments/StripeProcessor.cs — one implementation
public class StripeProcessor : IPaymentProcessor
{
    public string ProviderName => "Stripe";

    public bool ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Processing ${amount} via Stripe");
        return true;
    }

    public void Refund(decimal amount)
        => Console.WriteLine($"Refunding ${amount} via Stripe");
}
```

| Term | Meaning | In the example |
|---|---|---|
| **Interface** | A contract: members with no implementation | `IPaymentProcessor` |
| **Implement** | Provide every member of the interface | `class StripeProcessor : IPaymentProcessor` |
| **Signature** | Name, parameters and return type, with no body | `bool ProcessPayment(decimal amount);` |
| **Concrete class** | The class that does the real work | `StripeProcessor` |

- Interface members have **no access modifier**: they're public by default.
- In `$"Processing ${amount}"`, the first `$` starts the interpolated string and the second `$` is a plain dollar sign: `Processing $99.99 via Stripe`. The number uses the computer's **culture** ([Session 03 §4](../Session03/dotnet-backend-session-03-notes.md#4-type-conversion)): on a German machine it prints `99,99`.

**What the compiler checks:**

```text
new IPaymentProcessor()
error CS0144: Cannot create an instance of the abstract type or interface 'IPaymentProcessor'

public class HalfProcessor : IPaymentProcessor { /* no Refund */ }
error CS0535: 'HalfProcessor' does not implement interface member 'IPaymentProcessor.Refund(decimal)'

public class Priv : IP { void Pay() { } }      // forgot public
error CS0737: 'Priv' does not implement interface member 'IP.Pay()'. 'Priv.Pay()' cannot implement an interface member because it is not public.
```

### 5.3 Implementing multiple interfaces

List the interfaces after the colon, separated by **commas**. Every member of every interface must be implemented.

```csharp
public interface ILoggable
{
    void LogActivity(string action);
}

public class StripeProcessor : IPaymentProcessor, ILoggable
{
    public string ProviderName => "Stripe";
    public bool ProcessPayment(decimal amount) { /* ... */ return true; }
    public void Refund(decimal amount) { /* ... */ }
    public void LogActivity(string action) => Console.WriteLine($"[Stripe] {action}");
}
```

**One object, several "views":** each interface variable sees only that interface's members.

```mermaid
flowchart LR
    subgraph VARS["Variables"]
        direction TB
        V1["IPaymentProcessor asPayment"]
        V2["ILoggable asLoggable"]
    end
    subgraph OBJ["One StripeProcessor object"]
        direction TB
        M1["ProcessPayment, Refund,<br/>ProviderName"]
        M2["LogActivity"]
    end
    V1 -->|"sees"| M1
    V2 -->|"sees"| M2
```

```csharp
var stripe = new StripeProcessor();
ILoggable asLoggable = stripe;
asLoggable.LogActivity("viewed through ILoggable");   // [Stripe] viewed through ILoggable
// asLoggable.Refund(5m);
// error CS1061: 'ILoggable' does not contain a definition for 'Refund' ...
```

- With a base class **and** interfaces, the **base class comes first**: `class Dog : Animal, IJsonExportable`.
- **Real-world pattern:** classes often implement a domain interface (e.g. `IRepository`) and a cross-cutting one (e.g. `IDisposable`, [§7.2](#72-idisposable--resource-cleanup)).

**Why only one base class? The diamond problem.** If `Copier` could inherit from both `Printer` and `Scanner`, and both had their own `TurnOn()`, which one should `copier.TurnOn()` run? C# avoids the question by allowing **one** base class. Interfaces carry **no code**, so there's nothing to clash: one `public void TurnOn()` in `Copier` implements both `IPrinter.TurnOn()` and `IScanner.TurnOn()`.

```mermaid
flowchart LR
    subgraph CLS["Two base classes ❌"]
        direction TB
        D["Device<br/>TurnOn()"] --> P["Printer<br/>TurnOn(): warm up"]
        D --> S["Scanner<br/>TurnOn(): calibrate"]
        P --> C["Copier<br/>which TurnOn()? ❓"]
        S --> C
    end
    subgraph INT["Two interfaces ✅"]
        direction TB
        IP["IPrinter<br/>TurnOn();"] -.->|"implements"| C2["Copier<br/>one TurnOn() ✅"]
        IS["IScanner<br/>TurnOn();"] -.->|"implements"| C2
    end
    CLS ~~~ INT
```

### 5.4 Programming to the interface

```csharp
// Services/CheckoutService.cs
public static class CheckoutService
{
    public static void Checkout(IPaymentProcessor processor, decimal amount)
    {
        processor.ProcessPayment(amount);
    }
}

// Program.cs — the caller decides which implementation to pass in
CheckoutService.Checkout(new StripeProcessor(), 99.99m);   // Processing $99.99 via Stripe
CheckoutService.Checkout(new PayPalProcessor(), 49.50m);   // Processing $49.50 via PayPal
```

**`Checkout` depends only on the contract, never on `StripeProcessor` or `PayPalProcessor`. Swapping providers needs no change to the method.**

```mermaid
flowchart LR
    subgraph BEFORE["Without an interface"]
        direction TB
        B1["Checkout(<br/>StripeProcessor p)"] -->|"tied to"| B2["StripeProcessor only"]
    end
    subgraph AFTER["With an interface"]
        direction TB
        A1["Checkout(<br/>IPaymentProcessor p)"] -->|"depends on"| A2["IPaymentProcessor"]
        A3["Stripe"] -.->|"implements"| A2
        A4["PayPal"] -.->|"implements"| A2
        A5["Fake (tests)"] -.->|"implements"| A2
    end
    BEFORE ~~~ AFTER
```

The demo adds a `FakeProcessor` that moves no money and declines amounts over 100. A fake like this is how you'll **test** code later without calling a real payment provider:

```text
(fake) pretending to charge $250.00
  → Fake: ❌ declined
```

> **Key concept:** *"Depend on abstractions, not on concretions."* An interface is a promise: the caller relies on the promise, not on whoever keeps it.

**Preview: dependency injection (Session 08).** ASP.NET Core does exactly this for you. You register "when someone asks for `IPaymentProcessor`, give them a `StripeProcessor`" once, and every class that needs one just asks for the interface in its constructor:

```mermaid
flowchart LR
    REG["Register once:<br/>IPaymentProcessor<br/>→ StripeProcessor"] --> DI["Service container"]
    DI -->|"creates and passes"| SVC["CheckoutService(<br/>IPaymentProcessor p)"]
```

### 5.5 Default methods and static members (C# 8+)

Since C# 8, an interface **can** contain a method with a body (a **default method**) and **static** members. Only **instance** fields and constructors are still forbidden.

```csharp
public interface IReceiptPrinter
{
    static int Printed;                        // static field: allowed

    string FormatReceipt(decimal amount);      // must be implemented

    void PrintReceipt(decimal amount)          // default method: has a body
    {
        Printed++;
        Console.WriteLine($"Receipt #{Printed}: {FormatReceipt(amount)}");
    }
}

public class SimpleReceipt : IReceiptPrinter
{
    public string FormatReceipt(decimal amount) => $"Paid ${amount:F2}";
}

IReceiptPrinter printer = new SimpleReceipt();
printer.PrintReceipt(99.99m);   // Receipt #1: Paid $99.99
printer.PrintReceipt(49.50m);   // Receipt #2: Paid $49.50
```

> ⚠️ **Correction:** the deck says interfaces have "no fields". **Instance** fields are forbidden (`int count;` → `error CS0525: Interfaces cannot contain instance fields`), and so are constructors (`error CS0526: Interfaces cannot contain instance constructors`). But **static** fields and static methods are allowed since C# 8 (`static int Printed;` compiles). 🆕 C# 11 added `static abstract` members, used mainly by generic math; you won't need them in this course.

- A default method is reachable **only through the interface type**. `new SimpleReceipt().PrintReceipt(1m)` gives `error CS1061: 'SimpleReceipt' does not contain a definition for 'PrintReceipt'`.
- As the deck says: you'll **rarely** need default methods. Treat interfaces as pure contracts until you have a specific reason not to. Their main use is adding a method to a published interface without breaking every class that already implements it.

---

## 6. Abstract Class vs Interface

> ▶ **Run it:** `Session06.AbstractVsInterface` in [`Demo`](Demo/Session06.AbstractVsInterface/Program.cs) — `dotnet run --project Session06.AbstractVsInterface`

Both enforce a contract. **The choice depends on whether you're modelling shared identity and state (IS-A) or a capability (CAN-DO).**

### 6.1 Feature comparison

| Feature | Abstract class | Interface |
|---|---|---|
| Instance fields | ✅ Yes | ❌ No (CS0525) — static fields only |
| Constructors | ✅ Yes | ❌ No (CS0526) |
| Methods with a body | ✅ Yes | ✅ Yes, default methods (C# 8+) — rarely used |
| Abstract members (no body) | ✅ Marked `abstract` | ✅ Every normal member |
| Access modifiers on members | ✅ Any (`protected`, `private`…) | Public by default |
| How many per class | **One** base class (CS1721 for two) | **Many** interfaces |
| Can be created with `new` | ❌ No (CS0144) | ❌ No (CS0144) |
| Models | **IS-A** with shared state | **CAN-DO** across any types |

What they **share** and what only one of them has:

```mermaid
flowchart TD
    A["Abstract class only<br/>instance fields<br/>constructors<br/>protected members"] -->|"shares"| B["Both<br/>a contract to fulfil<br/>can't use new<br/>polymorphism"]
    I["Interface only<br/>many per class<br/>unrelated types<br/>no hierarchy"] -->|"shares"| B
```

### 6.2 Rule of thumb: IS-A vs CAN-DO

- **IS-A with shared state? → abstract class.** Every `Animal` has a `Name` and the same constructor. That shared identity and data belongs in an abstract class.
- **CAN-DO across unrelated types? → interface.** A `Dog` and a `Car` have nothing in common except that both **can** export to JSON.
- **When in doubt, prefer an interface.** It forces no hierarchy, and the class stays free to inherit from something else.

```mermaid
flowchart TD
    Q1{"Do the types share<br/>data or code?"} -->|"Yes"| Q2{"Is each one<br/>a kind of the base?"}
    Q1 -->|"No"| I["interface<br/>CAN-DO"]
    Q2 -->|"Yes"| A["abstract class<br/>IS-A"]
    Q2 -->|"No"| I
    I --> T["still needs shared code?<br/>add an abstract base too (§6.3)"]
```

```mermaid
flowchart LR
    subgraph ISA["IS-A: abstract class"]
        direction TB
        AN["abstract Animal<br/>Name, Describe()"] --> DG["Dog"]
        AN --> CT["Cat"]
    end
    subgraph CANDO["CAN-DO: interface"]
        direction TB
        JS["IJsonExportable<br/>ToJson()"]
        DG2["Dog"] -.->|"implements"| JS
        CAR["Car"] -.->|"implements"| JS
    end
    ISA ~~~ CANDO
```

```csharp
public abstract class Animal                     // IS-A: shared Name + constructor
{
    public string Name { get; }
    protected Animal(string name) => Name = name;
    public abstract string MakeSound();
    public string Describe() => $"{Name} the {GetType().Name} says {MakeSound()}";
}

public interface IJsonExportable                 // CAN-DO
{
    string ToJson();
}

public class Dog : Animal, IJsonExportable { /* ... */ }   // both
public class Cat : Animal { /* ... */ }                    // IS-A only
public class Car : IJsonExportable { /* ... */ }           // CAN-DO only

IJsonExportable[] exportables = { new Dog("Rex"), new Car("Corolla") };
// Dog  → { "type": "dog", "name": "Rex" }
// Car  → { "type": "car", "model": "Corolla" }

// IJsonExportable x = new Cat("Tom");
// error CS0266: Cannot implicitly convert type 'Cat' to 'IJsonExportable'. An explicit conversion exists (are you missing a cast?)
```

`ToJson()` uses a raw string literal with `$$` so the `{ }` of the JSON are plain text and `{{Name}}` is the hole ([Session 03 §3.5](../Session03/dotnet-backend-session-03-notes.md#35-strings-interpolation-verbatim-and-raw)).

Ask an object at runtime whether it has a capability with `is` ([§3.3](#33-type-checking-with-is)):

```csharp
string result = a is IJsonExportable ex ? ex.ToJson() : "can't export";
// Rex  → { "type": "dog", "name": "Rex" }
// Tom  → can't export
```

> ℹ️ The deck's example for CAN-DO is `ISerializable`. That's a real .NET interface, but it belongs to the old binary serialization system that modern .NET no longer uses, so the notes use a made-up `IJsonExportable` instead. The idea is the same.

### 6.3 Using both: `ILogger` and `BaseLogger`

> **Discussion (from the deck):** *"You have `ILogger` and `BaseLogger`. Which do you use and why?"* Think about what callers need to know and what code can be shared.

A common answer is **both, for different jobs**:

- **Callers** (method parameters, fields, constructors) use **`ILogger`**: they only need "something that can log".
- **Implementers** may inherit from **`BaseLogger`** to reuse shared code (here, the line format). They can also skip it and implement `ILogger` directly.

```mermaid
flowchart TD
    CALLER["Callers<br/>ILogger logger"] -->|"depend on"| IL["interface ILogger<br/>Log(level, message)"]
    BL["abstract BaseLogger<br/>formats the line once"] -.->|"implements"| IL
    CL["ConsoleLogger<br/>Write → console"] --> BL
    ML["MemoryLogger<br/>Write → list"] --> BL
```

```csharp
public interface ILogger
{
    void Log(string level, string message);
}

public abstract class BaseLogger : ILogger
{
    public void Log(string level, string message) => Write($"{level.ToUpper(),-5} | {message}");
    protected abstract void Write(string line);   // each logger decides where the line goes
}

public class ConsoleLogger : BaseLogger
{
    protected override void Write(string line) => Console.WriteLine($"  console: {line}");
}

ILogger logger = new ConsoleLogger();
logger.Log("info", "Order 42 created");   //   console: INFO  | Order 42 created
```

This is the same shape .NET itself uses: `ILogger` from `Microsoft.Extensions.Logging` is the interface every ASP.NET Core class asks for. ℹ️ The deck leaves the discussion open; check with the instructor for the answer they expect.

---

## 7. Common .NET Interfaces

> ▶ **Run it:** `Session06.CommonInterfaces` in [`Demo`](Demo/Session06.CommonInterfaces/Program.cs) — `dotnet run --project Session06.CommonInterfaces`

The .NET library is built on interfaces. **Knowing a few explains why things like `Sort()`, `using` and `foreach` work on your own types.**

| Interface | Gives a type… | Used by |
|---|---|---|
| `IComparable<T>` | a natural sort order | `List<T>.Sort()`, `Array.Sort()` |
| `IDisposable` | a cleanup method, `Dispose()` | the `using` statement |
| `IEnumerable<T>` | the ability to be looped over | `foreach`, LINQ |

### 7.1 `IComparable<T>` — natural sort order

`CompareTo(other)` returns a number that says where `this` goes compared with `other`:

| `a.CompareTo(b)` returns | Meaning | Example |
|---|---|---|
| **negative** | `a` comes **before** `b` | `2.9.CompareTo(3.5)` → `-1` |
| **zero** | same position | `3.0.CompareTo(3.0)` → `0` |
| **positive** | `a` comes **after** `b` | `3.5.CompareTo(2.9)` → `1` |

Only the **sign** matters, not the exact number.

```csharp
public class Student : IComparable<Student>
{
    public required string Name { get; set; }
    public double GPA { get; set; }

    // Sort ascending by GPA
    public int CompareTo(Student? other)
    {
        if (other is null)
        {
            return 1;   // convention: null sorts first
        }
        return GPA.CompareTo(other.GPA);   // reuse double's CompareTo
    }
}

var students = new List<Student>
{
    new Student { Name = "Alice", GPA = 3.5 },
    new Student { Name = "Bob", GPA = 2.9 },
    new Student { Name = "Carol", GPA = 3.9 }
};
students.Sort();   // uses CompareTo
// Bob (2.9), Alice (3.5), Carol (3.9)
```

```mermaid
flowchart LR
    SORT["students.Sort()"] --> PAIR["takes two students<br/>a, b"]
    PAIR --> CMP["a.CompareTo(b)"]
    CMP -->|"negative"| BEF["a before b"]
    CMP -->|"zero"| SAME["keep together"]
    CMP -->|"positive"| AFT["a after b"]
```

The same list before and after, with two of the comparisons `Sort()` makes along the way:

```mermaid
flowchart LR
    B["Before<br/>Alice 3.5<br/>Bob 2.9<br/>Carol 3.9"] -->|"Sort() calls CompareTo"| S["for example:<br/>Bob vs Alice → -1<br/>Carol vs Alice → 1"]
    S --> A["After<br/>Bob 2.9<br/>Alice 3.5<br/>Carol 3.9"]
```

> ⚠️ **Correction:** the deck's `Student` gives two warnings on .NET 10 with nullable reference types on (the default):
> ```text
> warning CS8618: Non-nullable property 'Name' must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring the property as nullable.
> warning CS8767: Nullability of reference types in type of parameter 'other' of 'int Student.CompareTo(Student other)' doesn't match implicitly implemented member 'int IComparable<Student>.CompareTo(Student? other)' (possibly because of nullability attributes).
> ```
> Fix: `required string Name` (or a constructor), and `CompareTo(Student? other)` with a `null` check, as shown above. The deck's `new List<Student> { ... }` is a placeholder: fill in real students.

- `List<T>.Sort()` and `Array.Sort()` call `CompareTo` **automatically** when the type implements `IComparable<T>`.
- If it doesn't, `Sort()` fails at **runtime**: `InvalidOperationException: Failed to compare two elements in the array.`
- For descending order, swap the two sides: `other.GPA.CompareTo(GPA)`. Sorting by other keys without changing the class needs lambdas, coming in Session 07.

### 7.2 `IDisposable` — resource cleanup

Some objects hold something outside .NET's memory: an **open file**, a **database connection**, a **network socket**. The garbage collector frees memory, but **not** these, at least not promptly. **`IDisposable` adds one method, `Dispose()`, that releases them now.**

```csharp
// IO/FileWriter.cs
public class FileWriter : IDisposable
{
    private StreamWriter _writer;

    public FileWriter(string path) => _writer = new StreamWriter(path);

    public void Write(string text) => _writer.WriteLine(text);

    public void Dispose() => _writer?.Dispose();
}

// Program.cs — 'using' calls Dispose() automatically at the closing brace
using (var writer = new FileWriter("log.txt"))
{
    writer.Write("Hello");
}   // Dispose() runs here — file closed even if an exception occurs
```

The demo's `FileWriter` prints when it opens and closes, so you can watch the order:

```text
--- 7.2 Dispose runs even after an exception ---
  open    session06-log.txt
  Dispose session06-log.txt → file closed
  caught  something broke (the file was already closed)
```

```mermaid
flowchart LR
    U["using (var w = ...)"] --> OPEN["object created<br/>file opened"]
    OPEN --> BODY["block runs<br/>w.Write(...)"]
    BODY -->|"normal end"| DISP["w.Dispose()<br/>file closed"]
    BODY -->|"exception"| DISP
    DISP --> NEXT["code after the block<br/>or the catch"]
```

- `using (...) { }` is short for `try { ... } finally { writer.Dispose(); }` ([Session 04 §6.1](../Session04/dotnet-backend-session-04-notes.md#61-try--catch--finally)). `finally` always runs, which is why the file is closed even after an exception:

```mermaid
flowchart LR
    subgraph YOU["What you write"]
        direction TB
        Y["using (var w =<br/>new FileWriter(p))<br/>{ w.Write(#quot;Hello#quot;); }"]
    end
    subgraph COMP["What the compiler makes"]
        direction TB
        T["var w = new FileWriter(p);"] --> TR["try { w.Write(#quot;Hello#quot;); }"]
        TR --> F["finally { w.Dispose(); }"]
    end
    YOU -->|"compiles to"| COMP
```

- **Without `Dispose()`**, a `StreamWriter` may keep your text in memory: the demo's Common Mistakes show the file still **empty** before `Dispose()` runs.
- 🆕 **using declaration** (C# 8): no braces. `Dispose()` runs at the end of the enclosing block (here, the method):

```csharp
static void WriteWithDeclaration(string path)
{
    using var writer = new FileWriter(path);
    writer.Write("Third");
}   // Dispose() runs here
```

> ℹ️ **When to implement `IDisposable`:** the deck says "when your class holds unmanaged resources". In everyday code the trigger is simpler: **your class owns a field that is itself `IDisposable`** (like `FileWriter` owning a `StreamWriter`), so your `Dispose()` passes the call on. Holding raw OS handles yourself is rare and needs the full *dispose pattern* (see Links).

### 7.3 `IEnumerable<T>` — iteration support

**Anything that implements `IEnumerable<T>` can be used in `foreach`.** Arrays, `List<T>`, `Queue<T>`, `Stack<T>`, `HashSet<T>` and `Dictionary<K,V>` all implement it. That's why `foreach` works on all of them in the same way.

```mermaid
flowchart TD
    IE["IEnumerable#lt;T#gt;<br/>can be looped over"]
    ARR["T[] array"] -.->|"implements"| IE
    LST["List#lt;T#gt;"] -.->|"implements"| IE
    QU["Queue#lt;T#gt;"] -.->|"implements"| IE
    STK["Stack#lt;T#gt;"] -.->|"implements"| IE
    IE --> FE["foreach"]
    IE --> LQ["LINQ: Where, Select…"]
```

**What `foreach` really does:** the compiler turns it into calls on an **enumerator**, a small object that walks through the collection one item at a time. `MoveNext()` moves to the next item and returns `false` at the end; `Current` is the item it's on.

```mermaid
flowchart TD
    F["foreach (var x in items)"] --> G["e = items.GetEnumerator()"]
    G --> M{"e.MoveNext()?"}
    M -->|"true"| C["x = e.Current<br/>run the loop body"]
    C --> M
    M -->|"false"| D["e.Dispose()<br/>loop ends"]
```

`IEnumerable<T>` is essentially a promise to provide `GetEnumerator()`, which is why anything that implements it works in `foreach`. (For arrays the compiler writes a faster index loop instead, with the same result.)

**Accept `IEnumerable<T>`** to work with any collection:

```csharp
static int Total(IEnumerable<int> numbers)
{
    int sum = 0;
    foreach (int n in numbers)
    {
        sum += n;
    }
    return sum;
}

Total(new[] { 1, 2, 3 });                         // 6   an array
Total(new List<int> { 4, 5, 6 });                 // 15  a list
Total(new Queue<int>(new[] { 7, 8, 9 }));         // 24  a queue
```

**Return `IEnumerable<T>`** so callers can only loop over the result. You can change the internal collection type later without breaking them:

```csharp
static IEnumerable<string> GetTopNames(List<Student> all) { /* builds a List<string> */ }

IEnumerable<string> names = GetTopNames(students);   // Alice, Carol
// names.Add("Dan");
// error CS1061: 'IEnumerable<string>' does not contain a definition for 'Add' ...
```

- **LINQ** (`Where`, `Select`, `OrderBy`…) works on `IEnumerable<T>`: write it once, use it on any collection. It needs lambdas, from Session 07.
- **You'll see it everywhere:** EF Core query results, repository return types and LINQ chains all use `IEnumerable<T>` or its async version `IAsyncEnumerable<T>`.

---

## 8. Debugging Abstractions

With interfaces and abstract classes, the **variable type** (what the code says) and the **object type** (what's really there) are often different. The debugger shows both.

| Action | Visual Studio 2026 | VS Code |
|---|---|---|
| See the real type behind an interface variable | Hover: the **Type** column shows `IPaymentProcessor {StripeProcessor}` | Hover or the **Variables** panel: the real type is shown next to the value |
| Check a type while paused | **Immediate Window** (`Ctrl+Alt+I`): `processor is ILoggable` | **Debug Console**: `processor is ILoggable` |
| Watch a cast before running it | **Watch**: `shape as Rectangle` → `null` | **Watch**: same |
| Which override / implementation runs? | **F11** on `n.Send()` or `processor.ProcessPayment(...)` lands in the real class | **F11**, same |
| Jump to all implementations | Right-click an interface member → **Go To Implementation** (`Ctrl+F12`) | Right-click → **Go to Implementations** (`Ctrl+F12`) |
| Stop when a cast fails | **Exception Settings** (`Ctrl+Alt+E`) → tick `System.InvalidCastException` | **Breakpoints** panel → tick **All Exceptions** / **User-Unhandled Exceptions** |

> **Try it:** in `Session06.AbstractClasses`, set a breakpoint on `item.Send();` inside the 4.4 loop, press **F5**, then **F11** each time round: you land in `EmailNotification.Send()`, then `SmsNotification.Send()`. Then right-click `Send` in `Notification.cs` → **Go To Implementation** to list all three overrides.

Docs: [Navigate code (VS)](https://learn.microsoft.com/visualstudio/ide/navigating-code) · [Debugging C# in VS Code](https://code.visualstudio.com/docs/csharp/debugging)

---

## 9. Common Mistakes

> ▶ **Run it:** `Session06.CommonMistakes` in [`Demo`](Demo/Session06.CommonMistakes/Program.cs) — `dotnet run --project Session06.CommonMistakes`

| Mistake | What goes wrong | Do this instead |
|---|---|---|
| `new Shape()` when `Shape` is abstract | CS0144 | Create a derived class: `Shape s = new Circle(2);` |
| A derived class misses an abstract member | CS0534 | Override every abstract member |
| A class misses an interface member | CS0535 | Implement every member of every interface |
| Implementing an interface member without `public` | CS0737 | Mark it `public` |
| `(Circle)shape` without checking | `InvalidCastException` at runtime | `if (shape is Circle c)` |
| Using the result of `as` without checking for `null` | `NullReferenceException` (warning CS8602) | Check for `null`, or use `is` |
| `shape.Side` through a `Shape` variable | CS1061: the base type doesn't have it | `if (shape is Square sq) sq.Side` |
| A field in an interface | CS0525 | A property in the interface; the field in the class |
| Calling a default interface method on the class type | CS1061 | Call it through an interface variable |
| `CompareTo(Student other)` | Warning CS8767 | `CompareTo(Student? other)` with a null check |
| `Sort()` on a type without `IComparable<T>` | `InvalidOperationException` at runtime | Implement `IComparable<T>` |
| Forgetting to `Dispose()` a file writer | Data not written yet, file stays open | `using (...) { }` or `using var` |
| An abstract class for a CAN-DO capability | CS1721 when a class also needs another base | Make the capability an interface |
| Top-level calls in a second file | CS8802 | Put the method in a class; call it from `Program.cs` |

---

## 10. Summary

- **Polymorphism** has two forms: **compile-time** (overloading, chosen by the compiler) and **runtime** (overriding, chosen by the real object). The runtime form lets one loop handle mixed types.
- **`is`** checks a type, and with a pattern (`is Circle c`) converts it in one step. **`as`** returns `null` instead of throwing. A cast `(T)x` throws `InvalidCastException`.
- An **abstract class** is a **partial** blueprint: it can hold state, constructors and shared code, but can't be created with `new`.
- **Abstract members** have no body and **must** be overridden; **concrete** members are shared as they are.
- An **interface** is a **pure contract**: no instance fields, no constructors, members public by default. A class can implement **many**.
- **Program to the interface:** methods that take `IPaymentProcessor` work with any processor, including fakes for tests. This is the basis of dependency injection (Session 08).
- **IS-A with shared state → abstract class. CAN-DO across unrelated types → interface.** When in doubt, prefer an interface; combine both when callers need a contract and implementers need shared code.
- **`IComparable<T>`** powers `Sort()`, **`IDisposable`** powers `using`, **`IEnumerable<T>`** powers `foreach` and LINQ.

---

## 11. Lab: IPrintable

> ▶ **Starter code:** [`Lab/Session06.Lab`](Lab/Session06.Lab/Program.cs) — empty `IPrintable`, `Book` and `Movie` types in `Models/` with TODOs. Run it with `dotnet run --project Session06.Lab` from the `Lab` folder.

This is the **in-session lab** (15 minutes on the agenda).

**Acceptance criteria:**

- [ ] Define an interface `IPrintable` with one method: `void Print()`.
- [ ] Create a `Book` class with `Title` and `Author` properties that implements `IPrintable` — `Print()` writes `"Book: {Title} by {Author}"`.
- [ ] Create a `Movie` class with `Title` and `Year` properties that implements `IPrintable` — `Print()` writes `"Movie: {Title} ({Year})"`.
- [ ] Create a `List<IPrintable>` containing several books and movies, loop over it, and call `Print()` on each item.

```mermaid
flowchart LR
    subgraph TYPES["Types"]
        direction TB
        IP["IPrintable<br/>void Print()"]
        BK["Book<br/>Title, Author"] -.->|"implements"| IP
        MV["Movie<br/>Title, Year"] -.->|"implements"| IP
    end
    subgraph RUN["Program.cs"]
        direction TB
        L["List#lt;IPrintable#gt;"] --> F["foreach item"]
        F --> P["item.Print()"]
    end
    TYPES ~~~ RUN
```

### Hints

| Requirement | Hint |
|---|---|
| The interface | `public interface IPrintable { void Print(); }` — no body, no `public` on the member ([§5.2](#52-defining-and-implementing-an-interface)). |
| `Book : IPrintable` | `Print()` must be `public`, or you get CS0737. |
| `Title` / `Author` warning CS8618 | `= ""`, a constructor, or `required` ([Session 05 §3.2](../Session05/dotnet-backend-session-05-notes.md#32-class-anatomy)). |
| The list | `List<IPrintable> items = new List<IPrintable> { new Book { ... }, new Movie { ... } };` — a Book and a Movie fit in the same list because both are `IPrintable`. |
| The loop | `foreach (IPrintable item in items) item.Print();` — each object's own `Print()` runs ([§5.4](#54-programming-to-the-interface)). |

> ℹ️ Session 05's notes said the `WorkItem` lab would be **refactored into an abstract class** this session, but the Session 06 deck doesn't include that exercise. Good extra practice: make `WorkItem` `abstract` and `Summarize()` `abstract`. Check with the instructor whether it's expected.

---

## 12. Assignment: Shape Rendering System

> ▶ **Starter code:** [`Lab/Session06.Assignment`](Lab/Session06.Assignment/Program.cs) — empty `IDrawable`, `Shape`, `Circle`, `Rectangle`, `Triangle` and `IResizable` types in `Shapes/` with TODOs. Run it with `dotnet run --project Session06.Assignment` from the `Lab` folder.

Build a shape rendering system that exercises abstract classes, interfaces, and polymorphism.

**Acceptance criteria:**

- [ ] Define an interface `IDrawable` with a method `void Draw()`.
- [ ] Define an abstract class `Shape` with an abstract `double Area()` method and a concrete `void Describe()` method that prints the class name and area.
- [ ] Create `Circle` and `Rectangle` that extend `Shape` and implement `IDrawable` — each `Draw()` prints a short ASCII representation.
- [ ] Store several shapes in a `Shape[]` and loop over them calling both `Describe()` and `Draw()`.
- [ ] Add a `Triangle` class and verify that everything still compiles and runs without changing the loop.

**Bonus:** define a second interface `IResizable` with `void Scale(double factor)`. Implement it on `Circle` and `Rectangle`. Write a method that accepts `IEnumerable<IResizable>` and scales every element by a given factor.

```mermaid
flowchart TD
    SH["abstract Shape<br/>abstract Area()<br/>Describe()"] --> CI["Circle<br/>Radius<br/>bonus: IResizable"]
    SH --> RE["Rectangle<br/>Width, Height<br/>bonus: IResizable"]
    SH --> TR["Triangle<br/>added last"]
    CI -.->|"implements"| ID["IDrawable<br/>Draw()"]
    RE -.->|"implements"| ID
    TR -.->|"implements"| ID
```

```mermaid
flowchart LR
    A["Shape[] shapes"] --> L["foreach shape"]
    L --> D["shape.Describe()"]
    D --> Q{"shape is<br/>IDrawable d?"}
    Q -->|"Yes"| DR["d.Draw()"]
    Q -->|"No"| L
    DR --> L
```

> ℹ️ The loop goes over a `Shape[]`, but `Draw()` belongs to `IDrawable`, not to `Shape`. So `shape.Draw()` doesn't compile (CS1061). Two ways out: test with `if (shape is IDrawable d) d.Draw();` ([§3.3](#33-type-checking-with-is)), or declare `public abstract class Shape : IDrawable` with `public abstract void Draw();` so every shape must draw. The deck doesn't say which; check with the instructor.

### Hints

| Requirement | Hint |
|---|---|
| `Shape` | `public abstract class Shape` with `public abstract double Area();` ([§4.2](#42-abstract-members-vs-concrete-members)). |
| `Describe()` | `Console.WriteLine($"{GetType().Name}: area {Area():F2}");` — `Area()` here runs the derived override. |
| `Circle : Shape, IDrawable` | Base class first, then interfaces ([§5.3](#53-implementing-multiple-interfaces)). `Math.PI * Radius * Radius`. |
| ASCII `Draw()` | A rectangle: nested `for` loops printing `*` ([Session 03 §6](../Session03/dotnet-backend-session-03-notes.md#6-loops)). A circle can just be a few fixed lines like `" *** "`, `"*   *"`, `" *** "`. |
| `Triangle` | Add it to the array; the loop must stay exactly the same. That's the point of polymorphism ([§4.5](#45-adding-a-new-type)). |
| Bonus | `static void ScaleAll(IEnumerable<IResizable> items, double factor) { foreach (var item in items) item.Scale(factor); }` — a `Shape[]` isn't an `IEnumerable<IResizable>`, so build a `List<IResizable>` of the circles and rectangles ([§7.3](#73-ienumerablet--iteration-support)). |

### Starter skeleton

```csharp
// Shapes/IDrawable.cs
public interface IDrawable
{
    // TODO: void Draw();
}

// Shapes/Shape.cs
public abstract class Shape
{
    // TODO: public abstract double Area();
    // TODO: public void Describe() => ...
}

// Shapes/Circle.cs
public class Circle : Shape, IDrawable
{
    // TODO: Radius, constructor, override Area(), Draw()
}

// Program.cs
// TODO: Shape[] shapes = { new Circle(2), new Rectangle(4, 3) };
// TODO: foreach → Describe(), then Draw() if it's IDrawable
```

**How to run it:**

- **Visual Studio 2026:** open `Lab\Session06.Lab.slnx`, right-click `Session06.Assignment` → **Set as Startup Project** → `Ctrl+F5`.
- **VS Code:** `dotnet run --project Session06.Assignment` from the `Lab` folder.
- **Single file:** `dotnet run shapes.cs` works too; put the types **after** the top-level code.

---

## 13. Before Next Session

**Next: [Session 07, C# Language Features: Enums, Generics, Collections & Delegates](../Session07/dotnet-backend-session-07-notes.md)**

- **Enums** for strongly-typed named constants.
- **Generic** classes and methods: write once, work on any type.
- `List<T>`, `Dictionary<K,V>`, `Queue<T>`, `Stack<T>`.
- **Delegates** and **lambda expressions**: functions as values.

**To do:**

- [ ] Finish the IPrintable lab ([§11](#11-lab-iprintable)).
- [ ] Do the shape assignment ([§12](#12-assignment-shape-rendering-system)): Session 07 builds on interfaces when it introduces generics and typed collections.
- [ ] Step through `Session06.AbstractClasses` with **F11** and try **Go To Implementation** ([§8](#8-debugging-abstractions)).

**Think about:**

1. `Shape s = new Circle(5);` Does `s.Radius` compile? How do you get the radius?
2. What's the difference between `(Circle)s`, `s as Circle` and `s is Circle c` when `s` holds a `Rectangle`?
3. Why can't you write `new Notification(...)` when `Notification` is abstract, but you **can** write `Notification n = new EmailNotification(...)`?
4. A `Robot` already inherits from `Machine`. It also needs to be printable. Abstract class `Printable` or interface `IPrintable`? Why?
5. Why does `List<Student>.Sort()` throw if `Student` doesn't implement `IComparable<Student>`?
6. What does `using (var w = new FileWriter("log.txt")) { ... }` guarantee, even when the block throws?

<details>
<summary>Answers</summary>

1. No: `error CS1061`, because the **variable** type `Shape` has no `Radius`. Use `if (s is Circle c) Console.WriteLine(c.Radius);`.
2. `(Circle)s` throws `InvalidCastException`. `s as Circle` returns `null`. `s is Circle c` returns `false` and `c` isn't usable. Only the cast crashes.
3. An abstract class is incomplete, so the compiler blocks `new` on it (CS0144). A **variable** of the abstract type is fine: it can hold any derived object, and calls go to that object's overrides.
4. **Interface.** C# allows only one base class, and `Robot` already has `Machine` (`class Robot : Machine, Printable` → CS1721). "Printable" is a CAN-DO capability, so `class Robot : Machine, IPrintable`.
5. `Sort()` must compare two students, and without `CompareTo` it has no way to know which comes first: `InvalidOperationException: Failed to compare two elements in the array.`
6. `w.Dispose()` runs when the block ends, normally **or** through an exception, so the file is always closed. It works like `try { ... } finally { w.Dispose(); }`.

</details>

---

## 14. Links

**Polymorphism and type tests**

| Topic | Link |
|---|---|
| Polymorphism | <https://learn.microsoft.com/dotnet/csharp/fundamentals/object-oriented/polymorphism> |
| `is` operator and type patterns | <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/type-testing-and-cast> |
| Pattern matching | <https://learn.microsoft.com/dotnet/csharp/fundamentals/functional/pattern-matching> |
| `switch` expression | <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/switch-expression> |
| Casting and type conversions | <https://learn.microsoft.com/dotnet/csharp/programming-guide/types/casting-and-type-conversions> |

**Abstract classes and interfaces**

| Topic | Link |
|---|---|
| `abstract` keyword | <https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/abstract> |
| Abstract and sealed classes | <https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members> |
| Interfaces | <https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces> |
| `interface` keyword (default and static members) | <https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/interface> |
| Default interface methods tutorial | <https://learn.microsoft.com/dotnet/csharp/advanced-topics/interface-implementation/default-interface-methods-versions> |
| Collection expressions (C# 12) | <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions> |
| Dependency injection in .NET (preview) | <https://learn.microsoft.com/dotnet/core/extensions/dependency-injection> |

**Common .NET interfaces**

| Topic | Link |
|---|---|
| `IComparable<T>` | <https://learn.microsoft.com/dotnet/api/system.icomparable-1> |
| `IDisposable` | <https://learn.microsoft.com/dotnet/api/system.idisposable> |
| `using` statement and declaration | <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/using> |
| Implement a Dispose method | <https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-dispose> |
| `IEnumerable<T>` | <https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1> |
| `ILogger` (Microsoft.Extensions.Logging) | <https://learn.microsoft.com/dotnet/core/extensions/logging> |

**Debugging**

| Topic | Link |
|---|---|
| Navigate code, Go To Implementation (VS) | <https://learn.microsoft.com/visualstudio/ide/navigating-code> |
| Manage exceptions with the debugger (VS) | <https://learn.microsoft.com/visualstudio/debugger/managing-exceptions-with-the-debugger> |
| Debugging C# in VS Code | <https://code.visualstudio.com/docs/csharp/debugging> |
