namespace AbstractFactoryDemo;

// Concrete Product A2 — macOS family
public class MacButton : IButton
{
    private Action? _clickHandler;

    public void Render()
        => Console.WriteLine("  [Mac Button] Rounded corners, Aqua glass gradient, San Francisco font");

    public void OnClick(Action handler)
    {
        _clickHandler = handler;
        Console.WriteLine("  [Mac Button] Click handler registered via NSButton target-action pattern");
        handler();
    }
}
