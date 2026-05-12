# Builder Pattern

## What Is It?

The **Builder** pattern separates the *construction* of a complex object from its *representation*, so the same construction process can create different representations.

In plain English: instead of one giant constructor with many parameters, you use a dedicated object (the Builder) that lets you set only the parts you need, then call `Build()` at the end to get the finished product.

---

## The Problem It Solves

### Telescoping Constructor Anti-Pattern

```csharp
// Can you read this? Nobody can.
new House("concrete", "brick", "tile", true, false, true, 4, "oak floors", "white paint");
```

As optional features grow, so does the constructor. You end up either:
- Overloading it many times (telescoping), or
- Passing `null` / default values for things you don't need

Both are unmaintainable.

---

## Real-World Analogy

Think of **ordering a custom PC online:**

1. You pick a base chassis
2. You choose your CPU, RAM, storage
3. You optionally add a GPU, extra cooling, RGB lights
4. You click "Add to Cart" — the finished PC is assembled

The website is the **Director** (it knows valid configurations).  
The assembly line is the **Builder** (it knows how to put each component in).  
You get the **Product** only at the end.

---

## Participants (UML)

```
┌──────────────────────┐
│  <<interface>>       │
│   IHouseBuilder      │
│──────────────────────│
│ SetFoundation()      │
│ SetWalls()           │
│ SetRoof()            │
│ SetNumberOfRooms()   │
│ AddGarage()          │
│ AddSwimmingPool()    │
│ AddGarden()          │
│ Build(): House       │
└──────────┬───────────┘
           │ implements
   ┌───────┴────────┐
   │                │
┌──┴───────────┐  ┌─┴─────────────┐
│BrickHouseBld │  │WoodHouseBld   │
│(concrete)    │  │(concrete)     │
└──────────────┘  └───────────────┘

┌──────────────────┐   uses    ┌────────────────┐
│ConstructionDir.  │──────────>│ IHouseBuilder  │
│──────────────────│           └────────────────┘
│ BuildStarterHome │
│ BuildLuxuryHome  │
└──────────────────┘

┌──────────────────┐
│     House        │  ← Product
│──────────────────│
│ Foundation       │
│ Walls            │
│ Roof             │
│ NumberOfRooms    │
│ HasGarage        │
│ HasSwimmingPool  │
│ HasGarden        │
└──────────────────┘
```

| Participant | Role |
|---|---|
| `House` | The **product** — the complex object being constructed |
| `IHouseBuilder` | Declares all the construction steps |
| `BrickHouseBuilder` | Knows *how* to build with brick materials |
| `WoodHouseBuilder` | Knows *how* to build with wood materials |
| `ConstructionDirector` | Knows *what* to build (recipes / presets) |

---

## Key Insight: Director vs. Builder

- **Builder** answers: *"How do I attach a garage?"*
- **Director** answers: *"What steps make a luxury home?"*

They are completely decoupled. You can:
- Swap builders (brick → wood) without changing the Director
- Add new recipes to the Director without touching any Builder
- Skip the Director entirely and call the Builder directly (fluent chaining)

---

## Fluent Builder Variation

When methods return `this` (or the interface), you can chain calls:

```csharp
var house = new BrickHouseBuilder()
    .SetFoundation("raft slab")
    .SetWalls("insulated brick")
    .SetRoof("flat modern")
    .SetNumberOfRooms(4)
    .AddGarage()
    .Build();
```

You see this pattern everywhere in .NET:
- `StringBuilder.Append().AppendLine().ToString()`
- `IServiceCollection.AddScoped().AddSingleton()`
- `WebApplication.CreateBuilder().Build()`
- LINQ: `list.Where().OrderBy().Select().ToList()`

---

## When to Use

| Situation | Use Builder? |
|---|---|
| Object has many optional parameters | ✅ Yes |
| Different configurations of the same object are needed | ✅ Yes |
| Construction must happen in a specific order | ✅ Yes |
| Object is simple with 1–3 mandatory fields | ❌ No — just use a constructor |
| All fields are required (no optionality) | ❌ No — constructor or record is cleaner |

---

## When NOT to Use

- When the object is simple — Builder adds ceremony for no gain
- When all parameters are required — the constructor already communicates intent clearly
- When you only ever create one configuration — no need for the abstraction

---

## Common Mistakes

1. **Forgetting to call `Build()`** — the product never materialises
2. **Mutating the builder after `Build()`** — if `Build()` returns the same internal object, later mutations will corrupt already-built instances (reset the internal state in `Build()` if the builder is meant to be reused)
3. **Putting business logic in the builder** — builders construct; they don't validate business rules
4. **Making the Director mandatory** — the Director is optional; clients can use the builder directly for custom objects

---

## Project Structure

```
04-builder/
├── README.md                      ← You are here
└── BuilderDemo/
    ├── House.cs                   ← Product
    ├── IHouseBuilder.cs           ← Builder interface
    ├── BrickHouseBuilder.cs       ← Concrete builder (brick)
    ├── WoodHouseBuilder.cs        ← Concrete builder (wood)
    ├── ConstructionDirector.cs    ← Director
    └── Program.cs                 ← Demo driver
```

---

## Mini-Challenge

Try extending the workshop on your own:

1. Add a **`GlassHouseBuilder`** that uses glass walls and a transparent roof
2. Add a new Director recipe: **`BuildVacationCabin()`** — 2 rooms, garden, no garage, no pool
3. Add a **`NumberOfFloors`** property to `House` and wire it through the interface and both builders
4. (Hard) Make `Build()` reset the builder's internal state so the same builder instance can be reused to construct multiple houses
