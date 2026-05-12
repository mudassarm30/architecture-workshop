namespace SingletonDemo;

// Thread-safe Singleton using Lazy<T>
// Lazy<T> guarantees: initialization runs exactly once, even under concurrent access
public class ThreadSafeConfig
{
    private static readonly Lazy<ThreadSafeConfig> _lazy =
        new(() => new ThreadSafeConfig());

    public string Environment { get; set; } = "Development";

    private ThreadSafeConfig()
    {
        Console.WriteLine($"[ThreadSafeConfig] Instance created (HashCode: {GetHashCode()})");
    }

    public static ThreadSafeConfig Instance => _lazy.Value;
}
