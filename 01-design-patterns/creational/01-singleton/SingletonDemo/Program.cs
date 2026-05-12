using SingletonDemo;

Console.WriteLine("=== NAIVE (Broken) Config — No Singleton ===\n");

var config1 = new NaiveConfig();
var config2 = new NaiveConfig();
config1.Environment = "Production";

Console.WriteLine($"\nconfig1.Environment = {config1.Environment}");
Console.WriteLine($"config2.Environment = {config2.Environment}");
Console.WriteLine($"Same instance? {ReferenceEquals(config1, config2)}");
Console.WriteLine("Problem: Two parts of the app disagree on the environment!\n");

// ─────────────────────────────────────────────────────────────
Console.WriteLine("=== SINGLETON AppConfig (basic) ===\n");

var cfg1 = AppConfig.GetInstance();
var cfg2 = AppConfig.GetInstance();
cfg1.Environment = "Production";

Console.WriteLine($"\ncfg1.Environment = {cfg1.Environment}");
Console.WriteLine($"cfg2.Environment = {cfg2.Environment}");
Console.WriteLine($"Same instance? {ReferenceEquals(cfg1, cfg2)}");
Console.WriteLine("Both see 'Production' — they ARE the same object.\n");

// ─────────────────────────────────────────────────────────────
Console.WriteLine("=== THREAD-SAFE Singleton (Lazy<T>) ===\n");
Console.WriteLine("Spawning 5 threads, all calling Instance simultaneously...\n");

var hashCodes = new System.Collections.Concurrent.ConcurrentBag<int>();

var threads = Enumerable.Range(1, 5).Select(_ => new Thread(() =>
{
    var instance = ThreadSafeConfig.Instance;
    hashCodes.Add(instance.GetHashCode());
})).ToList();

threads.ForEach(t => t.Start());
threads.ForEach(t => t.Join());

Console.WriteLine($"\nDistinct hash codes across 5 threads: {hashCodes.Distinct().Count()}");
Console.WriteLine(hashCodes.Distinct().Count() == 1
    ? "All threads got the SAME instance. Thread-safe Singleton works!"
    : "RACE CONDITION — multiple instances created!");
