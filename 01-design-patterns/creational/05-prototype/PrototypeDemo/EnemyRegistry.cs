namespace PrototypeDemo;

// Registry stores pre-configured prototype instances.
// Clients call Get() which always returns a fresh clone — never the stored master.
public class EnemyRegistry
{
    private readonly Dictionary<string, Enemy> _prototypes = new();

    public void Register(string key, Enemy prototype) =>
        _prototypes[key] = prototype;

    public Enemy Get(string key)
    {
        if (!_prototypes.TryGetValue(key, out var prototype))
            throw new KeyNotFoundException($"No prototype registered for key '{key}'.");

        return prototype.Clone();
    }

    public IEnumerable<string> Keys => _prototypes.Keys;
}
