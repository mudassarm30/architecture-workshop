# Singleton Pattern

## What Is It?

The Singleton pattern ensures a class has **exactly one instance** and provides a **global point of access** to it.

It is one of the five Creational patterns from the Gang of Four (GoF). Creational patterns deal with *how objects are created* — Singleton is the most restrictive: it says only one object of this type may ever exist.

---

## The Problem It Solves

Some objects in a system should only exist once. If you allow unrestricted instantiation, two parts of the app can each create their own copy of the same "shared" object and end up with **inconsistent state** — silently, with no error thrown.

```
ModuleA creates ConfigObject   → Environment = "Development"
ModuleB creates ConfigObject   → Environment = "Development"

ModuleA sets Environment = "Production"

ModuleA reads Environment  →  "Production"   ✓
ModuleB reads Environment  →  "Development"  ✗  (stale, wrong)
```

The two modules are now operating on different assumptions about the system state. This class of bug is hard to trace because nothing throws an exception — the code just behaves incorrectly.

---

## Real-World Analogy

Think of the **President of a country**. There is exactly one President at any given time. If someone needs to "get the President," they don't create a new one — they get the existing one. The country controls how that reference is obtained and guarantees there is only one.

The Singleton class plays the same role: it controls its own instantiation and hands out the same object on every request.

Other real-world parallels:
- A country has one **central bank**
- A computer has one **operating system kernel** running at a time
- A restaurant kitchen has one **head chef** making final calls

---

## Structure

```
┌──────────────────────────────────────────┐
│              Singleton                   │
├──────────────────────────────────────────┤
│  - _instance : Singleton  (static)       │
├──────────────────────────────────────────┤
│  - Singleton()            (private ctor) │
│  + GetInstance() : Singleton  (static)   │
│  + SomeOperation()                       │
└──────────────────────────────────────────┘
```

### Participants

| Element | Role |
|---|---|
| Private constructor | Prevents any external `new` calls |
| Private static field `_instance` | Holds the one and only instance |
| Public static `GetInstance()` | The only door in — creates on first call, returns existing on all subsequent calls |

---

## Variations

### 1. Basic Singleton (single-threaded)

```csharp
public class AppConfig
{
    private static AppConfig? _instance;

    private AppConfig() { }

    public static AppConfig GetInstance()
    {
        _instance ??= new AppConfig();
        return _instance;
    }
}
```

**Limitation:** Not safe under concurrent access. Two threads can both evaluate `_instance == null` as true simultaneously and each create a new instance before either assignment completes.

---

### 2. Thread-Safe Singleton with `Lazy<T>` (recommended)

```csharp
public class AppConfig
{
    private static readonly Lazy<AppConfig> _lazy =
        new(() => new AppConfig());

    private AppConfig() { }

    public static AppConfig Instance => _lazy.Value;
}
```

`Lazy<T>` uses the CLR's type initialisation guarantees to ensure the factory delegate runs **exactly once**, even when multiple threads race to access `.Value` for the first time. No locks needed in application code.

---

### 3. Double-Checked Locking (legacy pattern)

```csharp
private static AppConfig? _instance;
private static readonly object _lock = new();

public static AppConfig GetInstance()
{
    if (_instance is null)
    {
        lock (_lock)
        {
            _instance ??= new AppConfig();
        }
    }
    return _instance;
}
```

This was the standard pre-.NET 4 approach. `Lazy<T>` is cleaner and preferred today — use double-checked locking only if you need to understand legacy codebases.

---

## When to Use

- Managing a **shared resource** — database connection pool, HTTP client, file system wrapper
- Enforcing a **single source of truth** — application configuration, feature flags
- **Coordination points** — event bus, message queue client, audit logger
- **Hardware abstraction** — a driver that must not send conflicting commands to the same device

---

## When NOT to Use

| Scenario | Why to avoid |
|---|---|
| Hiding dependencies | Using Singleton as a global variable couples every caller to the concrete class invisibly. Pass dependencies explicitly instead. |
| Unit-testable code | Singletons survive across tests. One test mutating `Instance.Environment` poisons the next test. Hard to mock without an interface. |
| Shared mutable state | Multiple callers writing to the same instance concurrently produces race conditions unless every property is thread-safe. |
| DI-managed services | In ASP.NET Core, register as `services.AddSingleton<T>()` and let the container enforce lifetime. No need to bake the pattern into the class. |

---

## Common Mistakes

**Mistake 1 — Public constructor left in**
Forgetting `private` on the constructor means anyone can still `new` the class, defeating the whole pattern.

**Mistake 2 — Not handling threads**
The basic `??=` check is not atomic. Always use `Lazy<T>` or a lock in multi-threaded code.

**Mistake 3 — Singleton as a service locator**
Calling `SomeService.Instance` deep inside business logic is a hidden dependency. The class becomes impossible to test in isolation. Prefer injecting an `ISomeService` interface.

**Mistake 4 — Overusing it**
Not every "I only need one of these" situation warrants a Singleton. If a DI container is in play, let it manage object lifetime. Baking Singleton into the class is an implementation detail that restricts future flexibility.

---

## Quick Reference

```
Problem  →  Multiple instances cause inconsistent shared state
Solution →  Private constructor + static accessor that creates once and caches
Best form (C#) →  Lazy<T> for automatic thread-safe lazy initialisation
Modern alternative →  services.AddSingleton<T>() in the DI container
```
