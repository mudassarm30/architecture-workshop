# Factory Method Pattern

## What Is It?

The Factory Method pattern defines an **interface for creating an object**, but lets **subclasses decide which class to instantiate**.

It is one of the five Creational patterns from the Gang of Four (GoF). Where Singleton restricts how many instances exist, Factory Method controls *who is responsible for creating an object* — and decouples that responsibility from the code that uses the object.

The pattern is also known as the **Virtual Constructor**.

---

## The Problem It Solves

When business logic is littered with `new ConcreteClass()` calls, the code is tightly coupled to that specific implementation. Two consequences follow:

**1. Adding a new variant requires modifying working code.**

```csharp
// Every new channel cracks open this method
public void Send(string channel, string message)
{
    if (channel == "email") { /* ... */ }
    else if (channel == "sms") { /* ... */ }
    else if (channel == "push") { /* ... */ }  // ← had to edit existing code
}
```

**2. Swapping implementations (e.g. real vs. fake for testing) is painful** because the `new` is buried inside business logic, not at the boundary where it could be controlled.

The Factory Method moves the `new` out of business logic and into a dedicated, overridable method. Business logic calls the factory method and works against an interface — it never names a concrete class.

---

## Real-World Analogy

A **logistics company** starts by delivering only by truck. Their system calls `new Truck()` everywhere. When they expand to sea freight, they can't edit every class. Instead, they introduce a `Transport` interface and let each logistics *type* decide what transport it creates:

- `RoadLogistics.CreateTransport()` → returns a `Truck`
- `SeaLogistics.CreateTransport()` → returns a `Ship`

The planning and billing logic never changes — it just calls `transport.Deliver()`. The *creator subclass* decides what gets built.

---

## Structure

```
┌──────────────────────────────────────────┐
│        NotificationService               │
│           (abstract Creator)             │
├──────────────────────────────────────────┤
│  # CreateNotifier() : INotifier  ← Factory Method (abstract)
│  + Notify(message)               ← Business logic, uses INotifier
└──────────┬──────────────┬────────────────┘
           │              │
           ▼              ▼
EmailNotification    SmsNotificationService
   Service           (Concrete Creators)
           │              │
           ▼              ▼
   EmailNotifier     SmsNotifier
   (Concrete Products — implement INotifier)
```

### Participants

| Element | Role |
|---|---|
| `INotifier` | **Product** — the interface all created objects implement |
| `EmailNotifier`, `SmsNotifier`, `PushNotifier` | **Concrete Products** — the actual objects instantiated |
| `NotificationService` | **Creator** — declares the abstract factory method; contains business logic that uses the product |
| `EmailNotificationService`, `SmsNotificationService` | **Concrete Creators** — override the factory method to return a specific product |

---

## Key Insight

The creator's business logic (`Notify`) is written **once** against the `INotifier` interface. It calls `CreateNotifier()` — a method it doesn't know the implementation of. Subclasses fill in that gap.

```
Client calls   →   Creator.Notify()
                        ↓
                 calls CreateNotifier()   ← polymorphic, subclass decides
                        ↓
                 receives an INotifier
                        ↓
                 calls notifier.Send()    ← works for any product
```

The business logic and the construction logic are **completely separated**.

---

## Variations

### 1. Full Factory Method (this workshop)

Each product variant gets its own creator subclass. Strictly follows the Open/Closed Principle — adding a channel means adding new files only.

```csharp
public abstract class NotificationService
{
    protected abstract INotifier CreateNotifier();

    public void Notify(string message)
    {
        var notifier = CreateNotifier();
        notifier.Send(message);
    }
}

public class EmailNotificationService : NotificationService
{
    protected override INotifier CreateNotifier() => new EmailNotifier();
}
```

---

### 2. Parameterised Factory (Simple Factory)

A single creator with a parameter. Not a GoF pattern but extremely common. Good when variants are few and stable.

```csharp
public INotifier Create(string channel) => channel switch
{
    "email" => new EmailNotifier(),
    "sms"   => new SmsNotifier(),
    "push"  => new PushNotifier(),
    _       => throw new NotSupportedException(channel)
};
```

**Trade-off:** Less class proliferation, but adding a new variant still requires modifying this method.

---

### 3. Factory Method with Default Implementation

The creator is not abstract — it provides a sensible default. Subclasses override only when they need something different.

```csharp
public class NotificationService
{
    protected virtual INotifier CreateNotifier() => new EmailNotifier();
}
```

---

### 4. Generic Factory Method

Eliminates concrete creator subclasses entirely when the product type is the only variation.

```csharp
public class NotificationService<T> where T : INotifier, new()
{
    public void Notify(string message)
    {
        var notifier = new T();
        notifier.Send(message);
    }
}

// Usage
var service = new NotificationService<SmsNotifier>();
service.Notify("Your OTP is 482910.");
```

---

## Open/Closed Principle in Practice

The Factory Method is a direct application of the **Open/Closed Principle**:

> Software entities should be **open for extension** but **closed for modification**.

Adding a `SlackNotifier` requires:
- `SlackNotifier.cs` — new file
- `SlackNotificationService.cs` — new file

It does **not** require touching:
- `INotifier.cs`
- `NotificationService.cs`
- `EmailNotificationService.cs`
- `SmsNotificationService.cs`
- `Program.cs`

Zero modifications to working, tested code.

---

## When to Use

- The exact type of object to create isn't known until runtime
- You want to give subclasses or users of a library control over what gets created
- You anticipate a growing set of product variants
- You need different implementations per environment — real `SmsNotifier` in production, `FakeSmsNotifier` in tests
- A framework needs extension points without exposing its internals

---

## When NOT to Use

| Scenario | Why to avoid |
|---|---|
| Fixed, small set of variants | A `switch` expression or Simple Factory is simpler and honest about what it does |
| DI container already in use | Register `INotifier` with a named/keyed binding — the container becomes the factory |
| Creator subclass does nothing else | If the only difference between subclasses is `return new X()`, consider a factory delegate (`Func<INotifier>`) instead |
| No abstraction needed | If only one product will ever exist, adding an interface and a factory is premature complexity |

---

## Common Mistakes

**Mistake 1 — Confusing Simple Factory with Factory Method**
A static helper method that switches on a string and returns a product is a Simple Factory, not a Factory Method. The pattern requires the factory method to be *overridable* — that's what makes it a pattern rather than a convenience function.

**Mistake 2 — Putting unrelated logic in the creator**
The abstract creator should only contain logic that is genuinely common to all variants. If you find yourself adding channel-specific branches inside `NotificationService`, the abstraction is leaking.

**Mistake 3 — Forgetting the product interface**
The value of the pattern comes from the client code depending on `INotifier`, not on `EmailNotifier`. If `Notify()` casts the result of `CreateNotifier()` to a concrete type, the decoupling is broken.

**Mistake 4 — Over-engineering with Factory Method when DI suffices**
In modern ASP.NET Core applications, `services.AddTransient<INotifier, EmailNotifier>()` with a keyed or named registration replaces much of what the pattern manually achieves. Reach for the pattern when you're not using a DI container, or when the creation logic is genuinely complex.

---

## Relationship to Other Patterns

| Pattern | Relationship |
|---|---|
| **Abstract Factory** | Groups multiple factory methods together to create *families* of related objects |
| **Template Method** | Factory Method is a specialisation of Template Method — the factory method is the "hook" that subclasses fill in |
| **Prototype** | An alternative to Factory Method when cloning an existing instance is cheaper than constructing a new one |
| **Simple Factory** | A non-GoF precursor — a single static method that switches on a parameter; less flexible but simpler |

---

## Quick Reference

```
Problem   →  Business logic coupled to concrete types via 'new'
Solution  →  Define a factory method in the creator; subclasses override it to return concrete products
Key rule  →  Creator's business logic depends only on the product interface, never on a concrete class
OCP proof →  Adding a new product = new files only, no edits to existing code
Modern C# →  Consider Func<INotifier> delegate or DI keyed registrations as lighter alternatives
```
