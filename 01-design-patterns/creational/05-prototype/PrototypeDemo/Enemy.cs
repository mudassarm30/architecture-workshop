namespace PrototypeDemo;

public class Enemy : IPrototype<Enemy>
{
    public string Name { get; set; } = string.Empty;
    public int Health { get; set; }
    public int AttackPower { get; set; }
    public List<string> Abilities { get; set; } = new();
    public Loot Loot { get; set; } = new();

    // Deep clone: value types copy by value automatically;
    // reference types (List, Loot) must be manually deep-copied.
    public Enemy Clone() => new Enemy
    {
        Name = this.Name,
        Health = this.Health,
        AttackPower = this.AttackPower,
        Abilities = new List<string>(this.Abilities),  // new list, same string values (strings are immutable — safe)
        Loot = this.Loot.Clone()                       // delegate to Loot's own Clone()
    };

    // Intentionally shallow — used to demonstrate the aliasing bug.
    public Enemy ShallowClone() => (Enemy)this.MemberwiseClone();

    public override string ToString() =>
        $"[{Name}] HP={Health} ATK={AttackPower} | Abilities=[{string.Join(", ", Abilities)}] | Loot={Loot}";
}
