# Session 06 — Practice Projects

Code for **Session 06: OOP II — Polymorphism, Abstraction & Interfaces**.
Study notes: [`dotnet-backend-session-06-notes.md`](dotnet-backend-session-06-notes.md)

Requires the **.NET 10 SDK** (`dotnet --version` → `10.0.x` or newer).

```text
Session06/
├── dotnet-backend-session-06-notes.md      ← the study notes
├── Demo/                                   ← read and run: one project per topic
│   ├── Session06.Demo.slnx
│   ├── Session06.Polymorphism/          notes §3   overloading vs overriding, is, as, casts, switch on type
│   ├── Session06.AbstractClasses/       notes §4   abstract Notification → Email/Sms/Push, abstract vs concrete members
│   ├── Session06.Interfaces/            notes §5   IPaymentProcessor, ILoggable, CheckoutService, default methods
│   ├── Session06.AbstractVsInterface/   notes §6   IS-A (Animal) vs CAN-DO (IJsonExportable), ILogger + BaseLogger
│   ├── Session06.CommonInterfaces/      notes §7   IComparable<T> + Sort, IDisposable + using, IEnumerable<T>
│   └── Session06.CommonMistakes/        notes §9   each mistake shown wrong ❌ and right ✅
└── Lab/                                    ← your turn: starters with TODOs
    ├── Session06.Lab.slnx
    ├── Session06.Lab/                   notes §11  in-session lab: IPrintable → Book, Movie
    └── Session06.Assignment/            notes §12  assignment: IDrawable + abstract Shape → Circle, Rectangle, Triangle
```

Each project keeps its types in feature folders (`Models/`, `Notifications/`, `Payments/`, `Services/`, `IO/`, `Shapes/`), one type per file. No program reads keyboard input, so they all run with F5 in VS Code too.

## Visual Studio 2026

1. **File → Open → Project/Solution** → `Demo\Session06.Demo.slnx`.
2. In Solution Explorer, right-click a project (e.g. `Session06.Interfaces`) → **Set as Startup Project**.
3. **Ctrl+F5** to run, or **F9** on a line then **F5** to debug and step into methods with **F11**.
4. For the lab and the assignment, open `Lab\Session06.Lab.slnx` (a separate solution) and set `Session06.Lab` or `Session06.Assignment` as the startup project.

## VS Code

```bash
cd Session06/Demo
```

```bash
dotnet run --project Session06.Interfaces
```

Swap `Session06.Interfaces` for any other demo project. To debug, open the `Session06` folder (`code .`), open a `Program.cs`, set a breakpoint with **F9**, and press **F5** → **C#**.

For the lab and the assignment:

```bash
cd Session06/Lab
```

```bash
dotnet run --project Session06.Lab
```

```bash
dotnet run --project Session06.Assignment
```

## Build everything

```bash
dotnet build Demo/Session06.Demo.slnx
```

```bash
dotnet build Lab/Session06.Lab.slnx
```

Both should report **0 warnings, 0 errors**.
