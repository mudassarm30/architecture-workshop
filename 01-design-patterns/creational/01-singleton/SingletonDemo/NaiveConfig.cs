namespace SingletonDemo;

// NAIVE VERSION — no protection against multiple instances
public class NaiveConfig
{
    public string Environment { get; set; } = "Development";
    public string DatabaseUrl { get; set; } = "localhost:5432";

    public NaiveConfig()
    {
        Console.WriteLine($"[NaiveConfig] New instance created (HashCode: {GetHashCode()})");
    }
}
