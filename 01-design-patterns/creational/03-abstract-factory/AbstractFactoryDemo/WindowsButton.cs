namespace AbstractFactoryDemo;

// Concrete Product A1 — Windows family
public class WindowsButton : IButton
{
    private Action? _clickHandler;

    public void Render()
        => Console.WriteLine("  [Windows Button] Flat rectangle, Win32 drop-shadow, Segoe UI font");

    public void OnClick(Action handler)
    {
        _clickHandler = handler;
        Console.WriteLine("  [Windows Button] Click handler registered via Win32 WM_LBUTTONUP");
        handler();
    }
}
