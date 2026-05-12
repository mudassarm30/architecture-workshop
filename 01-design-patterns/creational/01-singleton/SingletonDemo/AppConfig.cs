namespace SingletonDemo;

// Basic Singleton — single-threaded environments only
public class AppConfig
{
    private static AppConfig? _instance;

    public string Environment { get; set; } = "Development";
    public string DatabaseUrl { get; set; } = "localhost:5432";

    private AppConfig()
    {
        Console.WriteLine($"[AppConfig] Instance created (HashCode: {GetHashCode()})");
    }

    public static AppConfig GetInstance()
    {
        _instance ??= new AppConfig();
        return _instance;
    }
}
