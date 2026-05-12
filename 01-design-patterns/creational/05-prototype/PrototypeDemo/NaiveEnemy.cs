namespace PrototypeDemo;

// The naive approach — no Prototype pattern.
// Every "variant" requires manual field-by-field duplication.
// Add one new field and EVERY copy site must be updated manually.
public class NaiveEnemy
{
    public string Name { get; set; } = string.Empty;
    public int Health { get; set; }
    public int AttackPower { get; set; }
    public List<string> Abilities { get; set; } = new();
    public string LootItem { get; set; } = string.Empty;
    public int LootGold { get; set; }

    public static void Demonstrate()
    {
        Console.WriteLine("=== NAIVE APPROACH (No Pattern) ===\n");

        // Configure the "template" goblin manually every single time:
        var goblin1 = new NaiveEnemy
        {
            Name = "Goblin Scout",
            Health = 100,
            AttackPower = 15,
            Abilities = new List<string> { "Sneak", "Backstab" },
            LootItem = "Dagger",
            LootGold = 5
        };

        // Need a wounded variant? Copy every field by hand...
        var goblin2 = new NaiveEnemy
        {
            Name = "Goblin Scout",   // duplicated
            Health = 80,             // only this changed
            AttackPower = 15,        // duplicated
            Abilities = new List<string> { "Sneak", "Backstab" }, // duplicated
            LootItem = "Dagger",     // duplicated
            LootGold = 5             // duplicated
        };

        Console.WriteLine($"goblin1: {goblin1.Name} HP={goblin1.Health}");
        Console.WriteLine($"goblin2: {goblin2.Name} HP={goblin2.Health}");
        Console.WriteLine("\nProblems:");
        Console.WriteLine("  - 5 fields duplicated for a 1-field change");
        Console.WriteLine("  - Add a new field? Update EVERY copy site.");
        Console.WriteLine("  - Forgot a field? Silent bug at runtime.");
    }
}
