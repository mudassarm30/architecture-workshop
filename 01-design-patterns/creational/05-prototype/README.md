# 05 – Prototype Pattern

## 1. What Is the Prototype Pattern?

The **Prototype** pattern is a creational design pattern that lets you **copy existing objects** without making your code depend on their concrete classes.

Instead of creating a new object from scratch using `new`, you ask an existing object to clone itself. The cloned object is a full copy that you can then modify independently.

> **GoF definition:** *"Specify the kinds of objects to create using a prototypical instance, and create new objects by copying (cloning) this prototype."*

---

## 2. The Problem It Solves

Imagine you have a complex object that took many steps to configure — it loaded data from a database, applied business rules, and populated dozens of fields. Now you need a second object that is *almost* identical, with only one or two fields changed.

**Without Prototype:**
- You repeat all the expensive setup steps.
- You tightly couple the creation code to the concrete class.
- You violate DRY (Don't Repeat Yourself).

**With Prototype:**
- You clone the already-configured object in one call.
- You tweak only what needs to change.
- The creation code works against an interface — it never needs to know the real class.

---

## 3. Real-World Analogy

Think of a **document template** in Microsoft Word or Google Docs.

You design a beautifully formatted invoice template once — fonts, margins, tables, headers. Every time you need a new invoice, you don't rebuild it from scratch. You **duplicate the template**, then fill in the customer name and amounts.

The template is the *prototype*. The duplicate is the *clone*.

Another analogy: **cell division** in biology. A cell doesn't call `new Cell()` from a factory. It copies itself via mitosis and the daughter cell starts as an identical copy that then specialises.

---

## 4. UML / Structure

```
         «interface»
         IPrototype<T>
         ─────────────
         + Clone() : T
               ▲
               │ implements
     ┌─────────┴──────────┐
     │                    │
  ShallowClone         DeepClone
  (value-copy)         (full graph copy)


Main participants:

┌────────────────────────────────────────────────────┐
│  ICloneable / IPrototype<T>                        │
│  + Clone() : T  ← the contract                    │
└────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────┐
│  ConcretePrototype  (e.g. CharacterProfile)        │
│  - all fields                                      │
│  + Clone() : CharacterProfile                      │
│     → returns a copy of itself                     │
└────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────┐
│  Client                                            │
│  - holds a reference to IPrototype                 │
│  - calls Clone() to get new objects                │
│  - modifies the clone without touching original    │
└────────────────────────────────────────────────────┘
```

---

## 5. Shallow Copy vs Deep Copy — The Critical Distinction

This is the most important concept to understand before implementing.

### Shallow Copy
- Copies primitive fields **by value**.
- Copies reference fields **by reference** (pointer only — both original and clone point to the same nested object).
- Fast, but mutations to nested objects affect both copies.

### Deep Copy
- Recursively copies **every nested object** as well.
- Original and clone are completely independent.
- Safer, but more expensive.

```
Original Object:
┌────────────────────┐
│ Name = "Warrior"   │
│ Level = 10         │
│ Inventory ─────────┼──► [ Sword, Shield ]
└────────────────────┘

Shallow Clone:
┌────────────────────┐
│ Name = "Warrior"   │  ← own copy (string is immutable in C#, safe)
│ Level = 10         │  ← own copy (value type, safe)
│ Inventory ─────────┼──► [ Sword, Shield ]  ← SAME list! Danger!
└────────────────────┘

Deep Clone:
┌────────────────────┐
│ Name = "Warrior"   │  ← own copy
│ Level = 10         │  ← own copy
│ Inventory ─────────┼──► [ Sword, Shield ]  ← NEW list, own copy
└────────────────────┘
```

---

## 6. The Naive Problem (Without Prototype)

```csharp
// Every time you need a preset enemy, you manually re-configure it:
var goblin1 = new Enemy();
goblin1.Name = "Goblin";
goblin1.Health = 100;
goblin1.AttackPower = 15;
goblin1.Abilities = new List<string> { "Sneak", "Backstab" };
goblin1.Loot = new Loot { Gold = 5, Item = "Dagger" };

// Need another goblin? Copy-paste and pray you don't miss a field...
var goblin2 = new Enemy();
goblin2.Name = "Goblin";
goblin2.Health = 100;
goblin2.AttackPower = 15;
goblin2.Abilities = new List<string> { "Sneak", "Backstab" };
goblin2.Loot = new Loot { Gold = 5, Item = "Dagger" };
goblin2.Health = 80; // slightly wounded version
```

Problems:
- Brittle: add a new field and you must update every copy site.
- Verbose: 6 lines to create a "different" goblin.
- Error-prone: easy to forget a field.

---

## 7. Pattern Implementation

### Step 1 – Define the prototype interface
```csharp
public interface IPrototype<T>
{
    T Clone();
}
```

### Step 2 – Create the concrete prototype with Clone()
```csharp
public class Enemy : IPrototype<Enemy>
{
    public string Name { get; set; }
    public int Health { get; set; }
    public List<string> Abilities { get; set; }
    public Loot Loot { get; set; }

    public Enemy Clone() => new Enemy
    {
        Name = this.Name,
        Health = this.Health,
        Abilities = new List<string>(this.Abilities),  // deep copy the list
        Loot = this.Loot.Clone()                       // deep copy nested object
    };
}
```

### Step 3 – Use the prototype registry (optional but common)
```csharp
public class EnemyRegistry
{
    private readonly Dictionary<string, Enemy> _prototypes = new();

    public void Register(string key, Enemy prototype) =>
        _prototypes[key] = prototype;

    public Enemy Get(string key) => _prototypes[key].Clone();
}
```

### Step 4 – Client code
```csharp
var registry = new EnemyRegistry();
registry.Register("goblin", new Enemy { Name = "Goblin", Health = 100, ... });

var goblin1 = registry.Get("goblin");
var goblin2 = registry.Get("goblin");
goblin2.Health = 80; // wounded variant — original is untouched
```

---

## 8. C# Built-in: MemberwiseClone()

C# provides `Object.MemberwiseClone()` (protected method) that performs a **shallow copy** automatically. You call it inside your `Clone()` method:

```csharp
public Enemy ShallowClone() => (Enemy)this.MemberwiseClone();
```

It copies all value-type fields and reference-type *pointers*. For reference fields you still need to manually deep-copy.

---

## 9. When to Use the Prototype Pattern

| Use it when...                                              | Avoid it when...                                          |
|-------------------------------------------------------------|-----------------------------------------------------------|
| Object creation is expensive (DB queries, file I/O, network)| Objects are simple and cheap to construct                 |
| You need many variants of a pre-configured object           | Every object is truly unique from the start               |
| You want to hide the concrete class from the client         | Your class graph is shallow with no nested references     |
| You need a registry of pre-built configuration templates    | Deep copying is prohibitively complex or impossible       |
| Working with game entities, document templates, configs     | Circular references make cloning dangerous                |

---

## 10. Common Mistakes & Anti-Patterns

| Mistake                              | Consequence                                              |
|--------------------------------------|----------------------------------------------------------|
| Shallow-copying collections          | Clone shares the same List — mutation leaks to original  |
| Forgetting nested object deep copy   | Hidden aliasing bugs that surface only at runtime        |
| Using `Object.MemberwiseClone()` blindly | Silently shallow-copies everything — very easy to miss |
| Circular references without guards   | Infinite recursion / stack overflow during clone         |
| Implementing ICloneable (the BCL one)| Returns `object` — loses type safety; prefer your own `IPrototype<T>` |

---

## 11. Prototype vs Other Creational Patterns

| Pattern          | How it creates objects                    | Best for                                 |
|------------------|-------------------------------------------|------------------------------------------|
| Factory Method   | Subclass decides which class to create    | Families determined at design time       |
| Abstract Factory | Creates families of related objects       | Platform/theme switching                 |
| Builder          | Constructs step-by-step                   | Complex objects with many optional parts |
| **Prototype**    | **Clones an existing instance**           | **Cheap variants of expensive objects**  |
| Singleton        | One instance per application              | Shared stateless services                |

---

## 12. Mini-Challenge

Try this on your own after the workshop:

> You are building a **document editor**. A `Document` has a `Title` (string), `FontSize` (int), `Tags` (List\<string\>), and a `PageLayout` object with `Margins` and `Orientation`.
>
> 1. Implement `IPrototype<Document>` on `Document` with a proper deep clone.
> 2. Create a `TemplateLibrary` (the registry) that stores named document templates.
> 3. Clone a "ReportTemplate" and change only the `Title` and one `Tag` — verify the original template is unchanged.
> 4. **Bonus:** What happens if you use `MemberwiseClone()` instead of your deep clone? Write a test that exposes the bug.

---

## 13. Project Structure

```
05-prototype/
├── README.md
└── PrototypeDemo/
    ├── PrototypeDemo.csproj
    ├── Program.cs              ← demo driver
    ├── IPrototype.cs           ← generic clone interface
    ├── Loot.cs                 ← nested object (demonstrates deep copy need)
    ├── Enemy.cs                ← concrete prototype with deep Clone()
    ├── EnemyRegistry.cs        ← prototype registry
    └── NaiveEnemy.cs           ← naive version (the problem without pattern)
```
