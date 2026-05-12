namespace AbstractFactoryDemo;

// Concrete Product A3 — Linux family (GTK style)
// Added without touching ANY existing class. Open/Closed Principle in action.
public class LinuxButton : IButton
{
    public void Render()
        => Console.WriteLine("  [Linux Button] GTK theme, flat with system accent colour, Pango font");

    public void OnClick(Action handler)
    {
        Console.WriteLine("  [Linux Button] Click handler registered via GTK signal 'clicked'");
        handler();
    }
}
