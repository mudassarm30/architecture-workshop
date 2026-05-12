using PrototypeDemo;

// ─────────────────────────────────────────────────────────────
// STEP 1 – The Naive Problem (without Prototype)
// ─────────────────────────────────────────────────────────────
NaiveEnemy.Demonstrate();

Console.WriteLine("\n" + new string('─', 60) + "\n");

// ─────────────────────────────────────────────────────────────
// STEP 2 – Build the Prototype Registry
// ─────────────────────────────────────────────────────────────
Console.WriteLine("=== PROTOTYPE PATTERN – Registry Setup ===\n");

var registry = new EnemyRegistry();

registry.Register("goblin", new Enemy
{
    Name = "Goblin Scout",
    Health = 100,
    AttackPower = 15,
    Abilities = new List<string> { "Sneak", "Backstab" },
    Loot = new Loot { Gold = 5, Item = "Dagger" }
});

registry.Register("orc", new Enemy
{
    Name = "Orc Warrior",
    Health = 250,
    AttackPower = 40,
    Abilities = new List<string> { "Charge", "Shield Bash" },
    Loot = new Loot { Gold = 20, Item = "Battle Axe" }
});

registry.Register("dragon", new Enemy
{
    Name = "Fire Dragon",
    Health = 1000,
    AttackPower = 120,
    Abilities = new List<string> { "Fire Breath", "Tail Sweep", "Fly" },
    Loot = new Loot { Gold = 500, Item = "Dragon Scale" }
});

Console.WriteLine($"Registered prototypes: {string.Join(", ", registry.Keys)}\n");

// ─────────────────────────────────────────────────────────────
// STEP 3 – Clone and Customise (no manual field duplication!)
// ─────────────────────────────────────────────────────────────
Console.WriteLine("=== STEP 3 – Cloning Variants ===\n");

var goblinA = registry.Get("goblin");
var goblinB = registry.Get("goblin");
goblinB.Health = 60;
goblinB.Name = "Goblin Scout (Wounded)";
goblinB.Abilities.Add("Limp");           // extra ability on clone only

Console.WriteLine($"goblinA : {goblinA}");
Console.WriteLine($"goblinB : {goblinB}");
Console.WriteLine();

var bossOrc = registry.Get("orc");
bossOrc.Name = "Orc Warchief";
bossOrc.Health = 400;
bossOrc.AttackPower = 70;
bossOrc.Loot.Gold = 100;
bossOrc.Loot.Item = "Warchief Helm";

var regularOrc = registry.Get("orc");    // unaffected by boss changes

Console.WriteLine($"regularOrc : {regularOrc}");
Console.WriteLine($"bossOrc    : {bossOrc}");

// ─────────────────────────────────────────────────────────────
// STEP 4 – Prove independence: original prototype is untouched
// ─────────────────────────────────────────────────────────────
Console.WriteLine("\n=== STEP 4 – Prove Original Is Untouched ===\n");

var freshGoblin = registry.Get("goblin");
Console.WriteLine($"Fresh clone from registry: {freshGoblin}");
Console.WriteLine("→ goblinB's 'Limp' ability does NOT appear here — deep copy works.");

// ─────────────────────────────────────────────────────────────
// STEP 5 – Demonstrate the Shallow Copy Aliasing Bug
// ─────────────────────────────────────────────────────────────
Console.WriteLine("\n=== STEP 5 – Shallow Copy Bug Demonstration ===\n");

var originalDragon = new Enemy
{
    Name = "Fire Dragon",
    Health = 1000,
    AttackPower = 120,
    Abilities = new List<string> { "Fire Breath" },
    Loot = new Loot { Gold = 500, Item = "Dragon Scale" }
};

var shallowDragon = originalDragon.ShallowClone();  // uses MemberwiseClone()
shallowDragon.Name = "Frost Dragon";                // safe — string is immutable
shallowDragon.Abilities.Add("Ice Blast");           // DANGER: mutates shared list!
shallowDragon.Loot.Item = "Frost Crystal";          // DANGER: mutates shared Loot!

Console.WriteLine($"originalDragon : {originalDragon}");
Console.WriteLine($"shallowDragon  : {shallowDragon}");
Console.WriteLine("\n→ originalDragon now has 'Ice Blast' and 'Frost Crystal'!");
Console.WriteLine("  This is the shallow-copy aliasing bug. Use deep Clone() instead.\n");

// ─────────────────────────────────────────────────────────────
// STEP 6 – Deep Clone: the correct behaviour
// ─────────────────────────────────────────────────────────────
Console.WriteLine("=== STEP 6 – Deep Clone: Correct Behaviour ===\n");

var realDragon = new Enemy
{
    Name = "Fire Dragon",
    Health = 1000,
    AttackPower = 120,
    Abilities = new List<string> { "Fire Breath" },
    Loot = new Loot { Gold = 500, Item = "Dragon Scale" }
};

var deepClonedDragon = realDragon.Clone();
deepClonedDragon.Name = "Frost Dragon";
deepClonedDragon.Abilities.Add("Ice Blast");
deepClonedDragon.Loot.Item = "Frost Crystal";

Console.WriteLine($"realDragon        : {realDragon}");
Console.WriteLine($"deepClonedDragon  : {deepClonedDragon}");
Console.WriteLine("\n→ realDragon is completely unaffected. Deep clone is safe.");
