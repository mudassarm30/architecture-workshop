# 03 – Abstract Factory Pattern

## What Is It?

The **Abstract Factory** is a creational design pattern that provides an interface for creating **families of related objects** without specifying their concrete classes.

Where Factory Method creates *one* product, Abstract Factory creates *a coordinated suite* of products — all guaranteed to be from the same family and compatible with each other.

---

## The Problem It Solves

Suppose you are building a cross-platform UI framework. You need buttons, checkboxes, and dialogs — but each must look and behave differently on Windows, macOS, and Linux.

**Without the pattern**, you end up with:
- A single factory with enormous `if/else` or `switch` blocks
- No compile-time guarantee that button and checkbox come from the same platform
- Adding a new platform means editing every existing factory method — violating OCP

**With the pattern**:
- Each platform is encapsulated in its own factory class
- The type system prevents mixing Windows buttons with Mac checkboxes
- Adding a new platform means adding new classes only — no existing code is touched

---

## Real-World Analogy

Think of IKEA furniture collections. IKEA sells themed collections:

- **HEMNES** — wooden, traditional style
- **KALLAX** — modern, minimalist style

Each collection acts as an Abstract Factory. When you "choose HEMNES", you get a HEMNES desk, HEMNES chair, and HEMNES wardrobe — all guaranteed to match each other. You never accidentally mix styles from different collections.

---

## Pattern Structure

```
         <<interface>>
         IUIFactory
         ──────────────────────
         + CreateButton()  : IButton
         + CreateCheckbox(): ICheckbox
                ▲
    ┌───────────┼───────────┐
    │           │           │
WindowsUIFactory MacUIFactory LinuxUIFactory


<<interface>>              <<interface>>
IButton                    ICheckbox
  ▲                          ▲
  ├── WindowsButton           ├── WindowsCheckbox
  ├── MacButton               ├── MacCheckbox
  └── LinuxButton             └── LinuxCheckbox


Application (Client)
  - receives IUIFactory via constructor injection
  - only ever touches IButton and ICheckbox
  - never knows the concrete types
```

### Participants

| Participant | Role | In This Demo |
|---|---|---|
| **Abstract Factory** | Interface declaring creation methods per product type | `IUIFactory` |
| **Concrete Factory** | Creates a consistent family of products | `WindowsUIFactory`, `MacUIFactory`, `LinuxUIFactory` |
| **Abstract Product** | Interface for each product type | `IButton`, `ICheckbox` |
| **Concrete Product** | Platform-specific implementation of a product | `WindowsButton`, `MacCheckbox`, etc. |
| **Client** | Uses only abstractions; never references concrete classes | `Application` |

---

## Project Structure

```
AbstractFactoryDemo/
├── Program.cs               ← Entry point and demo driver
│
├── IUIFactory.cs            ← Abstract Factory interface
├── WindowsUIFactory.cs      ← Concrete Factory: Windows family
├── MacUIFactory.cs          ← Concrete Factory: macOS family
├── LinuxUIFactory.cs        ← Concrete Factory: Linux family
│
├── IButton.cs               ← Abstract Product A
├── WindowsButton.cs         ← Concrete Product A1
├── MacButton.cs             ← Concrete Product A2
├── LinuxButton.cs           ← Concrete Product A3
│
├── ICheckbox.cs             ← Abstract Product B
├── WindowsCheckbox.cs       ← Concrete Product B1
├── MacCheckbox.cs           ← Concrete Product B2
├── LinuxCheckbox.cs         ← Concrete Product B3
│
├── Application.cs           ← Client: uses IUIFactory only
└── NaiveUI.cs               ← Anti-pattern: before the solution
```

---

## How to Run

```bash
cd AbstractFactoryDemo
dotnet run
```

---

## Key Differences: Abstract Factory vs Factory Method

| Aspect | Factory Method | Abstract Factory |
|---|---|---|
| Creates | **One** product type | A **family** of related products |
| Structure | One factory method, subclassed | One factory interface, multiple methods |
| Use when | You need to defer creation of one type | You need guaranteed consistency across multiple types |
| Complexity | Lower | Higher — more classes, but more guarantees |

---

## Abstract Factory vs Builder

| Aspect | Abstract Factory | Builder |
|---|---|---|
| Focus | **Family** of related products | **Step-by-step construction** of one complex object |
| Result | Multiple objects returned | One complex object returned at the end |
| Products | Products are independent | Parts are assembled together |

---

## When to Use

- You need to ensure that objects from different product families are **never accidentally mixed**
- You want to switch an entire set of behaviours by swapping **one factory object** at runtime
- The system must be **independent of how products are created** and composed
- You are targeting **multiple platforms or environments** (UI toolkits, database drivers, cloud providers)

## When NOT to Use

- You only need to create **one type** of object — use Factory Method instead (simpler)
- The product families are unlikely to **grow or change** — the extra abstraction is overhead
- You have very few products (1-2 types) and don't anticipate more — YAGNI applies
- You need to **vary parts of one complex object** — use Builder instead

---

## Relation to SOLID Principles

| Principle | How Abstract Factory applies |
|---|---|
| **S** — Single Responsibility | Each factory class has one job: create one family |
| **O** — Open/Closed | Add a new family by adding new classes; zero changes to existing code |
| **L** — Liskov Substitution | Any `IUIFactory` can be substituted for any other; client works unchanged |
| **I** — Interface Segregation | `IUIFactory` declares only what is needed — no fat interface |
| **D** — Dependency Inversion | Client depends on `IUIFactory`, never on `WindowsUIFactory` |

---

## Common Mistakes & Anti-Patterns

1. **Putting the factory selection in the factory itself** — selection logic belongs at the composition root (e.g., `Program.cs`), not inside the factory.

2. **Mixing concrete types in the client** — if `Application` ever references `WindowsButton` directly, the pattern is broken.

3. **Using Abstract Factory when only one product type is needed** — Factory Method is simpler and sufficient.

4. **Making the factory a Singleton** — factories are usually stateless, but be careful about thread safety if you cache the factory.

5. **Adding a product type to only some factories** — all concrete factories must implement the full `IUIFactory` interface; a partial implementation will fail to compile, which is actually the pattern protecting you.

---

## Mini-Challenge

Try extending the demo on your own:

1. **Add a `ITextInput` product** with a `Render()` and `SetPlaceholder(string text)` method
2. Implement `WindowsTextInput`, `MacTextInput`, and `LinuxTextInput`
3. Add `CreateTextInput()` to `IUIFactory` and implement it in all three concrete factories
4. Update `Application` to also render and interact with a text input

**Bonus:** Implement a `ThemeFactory` (Dark / Light) that overrides the visual description of every widget — showing that factories can be composed or layered.

> **Tip:** Notice how adding `CreateTextInput()` to `IUIFactory` *forces* all concrete factories to implement it immediately — the compiler catches every incomplete factory at once. That's the pattern doing its job.
