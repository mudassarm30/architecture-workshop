namespace PrototypeDemo;

public class Loot : IPrototype<Loot>
{
    public int Gold { get; set; }
    public string Item { get; set; } = string.Empty;

    public Loot Clone() => new Loot
    {
        Gold = this.Gold,
        Item = this.Item
    };

    public override string ToString() => $"{Gold} gold + {Item}";
}
