using BuilderDemo;

Console.WriteLine("=== Builder Pattern Workshop ===\n");

// ── 1. Director-driven construction ──────────────────────────────────────────
Console.WriteLine("--- Scenario 1: Director builds a Brick Starter Home ---");
var brickDirector = new ConstructionDirector(new BrickHouseBuilder());
var brickStarter = brickDirector.BuildStarterHome();
Console.WriteLine(brickStarter);

Console.WriteLine("\n--- Scenario 2: Director builds a Wood Luxury Home ---");
var woodDirector = new ConstructionDirector(new WoodHouseBuilder());
var woodLuxury = woodDirector.BuildLuxuryHome();
Console.WriteLine(woodLuxury);

// ── 2. Client-driven construction (no Director, fluent chaining) ──────────────
// You don't have to use a Director. Clients can call the builder directly
// for custom builds — this is the "fluent builder" variation.
Console.WriteLine("\n--- Scenario 3: Custom build (no Director, fluent chaining) ---");
var customHouse = new BrickHouseBuilder()
    .SetFoundation("raft slab")
    .SetWalls("insulated brick")
    .SetRoof("flat modern")
    .SetNumberOfRooms(4)
    .AddGarage()
    .Build();
Console.WriteLine(customHouse);
