using AbstractFactoryDemo;

Console.WriteLine("==============================================");
Console.WriteLine("  ABSTRACT FACTORY PATTERN DEMO");
Console.WriteLine("  Cross-Platform UI Framework");
Console.WriteLine("==============================================");

// ── NAIVE APPROACH (the problem) ──────────────────────────────
Console.WriteLine("\n[1] NAIVE APPROACH — no pattern, no safety:");
var naiveApp = new NaiveApplication();
naiveApp.RenderUI("Windows");
naiveApp.RenderUI("Mac");
// What goes wrong: nothing stops this:
// naiveApp._factory.RenderButton("Windows") + RenderCheckbox("Mac")  ← mixed family!

// ── ABSTRACT FACTORY (the solution) ──────────────────────────
Console.WriteLine("\n\n[2] ABSTRACT FACTORY — Windows platform:");
IUIFactory windowsFactory = new WindowsUIFactory();
var windowsApp = new Application(windowsFactory);
windowsApp.BuildUI();
windowsApp.InteractWithUI();

Console.WriteLine("\n\n[3] ABSTRACT FACTORY — macOS platform:");
IUIFactory macFactory = new MacUIFactory();
var macApp = new Application(macFactory);
macApp.BuildUI();
macApp.InteractWithUI();

Console.WriteLine("\n\n[4] ABSTRACT FACTORY — Linux platform (added without modifying existing code!):");
IUIFactory linuxFactory = new LinuxUIFactory();
var linuxApp = new Application(linuxFactory);
linuxApp.BuildUI();
linuxApp.InteractWithUI();

// ── FACTORY SELECTION AT RUNTIME ─────────────────────────────
Console.WriteLine("\n\n[5] RUNTIME FACTORY SELECTION (simulate OS detection):");
string detectedOS = Environment.OSVersion.Platform == PlatformID.Unix ? "Linux" : "Windows";
Console.WriteLine($"     Detected OS: {detectedOS}");

IUIFactory runtimeFactory = detectedOS switch
{
    "Linux" => new LinuxUIFactory(),
    "Mac"   => new MacUIFactory(),
    _       => new WindowsUIFactory()
};

var runtimeApp = new Application(runtimeFactory);
runtimeApp.BuildUI();

Console.WriteLine("\n==============================================");
Console.WriteLine("  KEY OBSERVATIONS:");
Console.WriteLine("  1. Application class never mentioned Windows/Mac/Linux");
Console.WriteLine("  2. Adding Linux required ZERO changes to existing files");
Console.WriteLine("  3. Family consistency is enforced by the type system");
Console.WriteLine("  4. Swapping the factory changes the ENTIRE UI at once");
Console.WriteLine("==============================================\n");
