namespace AbstractFactoryDemo;

// The naive approach: one big class that uses string-based branching
// to decide which UI components to create.
//
// Problems:
//  1. Every time you add a new platform, you must find and edit this class
//  2. Nothing stops you mixing a WindowsButton with a MacCheckbox — they're incompatible
//  3. The client code is tightly coupled to all concrete implementations
//  4. Violates Open/Closed Principle — not closed for modification

public class NaiveUIFactory
{
    public string RenderButton(string platform)
    {
        if (platform == "Windows")
            return "[Windows Button: flat, rectangular, Win32 shadow]";
        else if (platform == "Mac")
            return "[Mac Button: rounded, aqua glass effect, CoreUI]";
        else
            throw new ArgumentException($"Unknown platform: {platform}");
        // To add Linux you must MODIFY this method — the Anti-pattern
    }

    public string RenderCheckbox(string platform)
    {
        if (platform == "Windows")
            return "[Windows Checkbox: square, Win32 tick mark]";
        else if (platform == "Mac")
            return "[Mac Checkbox: rounded square, CoreUI tick]";
        else
            throw new ArgumentException($"Unknown platform: {platform}");
        // Same problem: every new platform = more if/else here
    }
}

public class NaiveApplication
{
    private readonly NaiveUIFactory _factory = new();

    // DANGER: nothing stops a caller from mixing platforms!
    // RenderButton("Windows") + RenderCheckbox("Mac") = visual disaster
    public void RenderUI(string platform)
    {
        Console.WriteLine("--- Naive UI (no pattern) ---");
        Console.WriteLine(_factory.RenderButton(platform));
        Console.WriteLine(_factory.RenderCheckbox(platform));
    }
}
