namespace AbstractFactoryDemo;

// The Client
// Notice: this class has ZERO knowledge of Windows, Mac, or any concrete type.
// It only depends on IUIFactory, IButton, and ICheckbox.
// Swap the factory → the entire UI changes without touching this class.
public class Application
{
    private readonly IButton _button;
    private readonly ICheckbox _checkbox;

    // The factory is injected — the client never creates it.
    // This is Dependency Injection working hand-in-hand with Abstract Factory.
    public Application(IUIFactory factory)
    {
        _button = factory.CreateButton();
        _checkbox = factory.CreateCheckbox();
    }

    public void BuildUI()
    {
        Console.WriteLine("\n-- Rendering UI --");
        _button.Render();
        _checkbox.Render();
    }

    public void InteractWithUI()
    {
        Console.WriteLine("\n-- Interacting with UI --");
        _button.OnClick(() => Console.WriteLine("  >> Button clicked! Action executed."));

        _checkbox.Toggle();
        _checkbox.Render();
    }
}
