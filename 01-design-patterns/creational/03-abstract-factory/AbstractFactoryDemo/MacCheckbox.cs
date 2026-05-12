namespace AbstractFactoryDemo;

// Concrete Product B2 — macOS family
public class MacCheckbox : ICheckbox
{
    public bool IsChecked { get; private set; }

    public void Render()
        => Console.WriteLine($"  [Mac Checkbox] Rounded square, CoreUI tick mark — {(IsChecked ? "CHECKED" : "unchecked")}");

    public void Toggle()
    {
        IsChecked = !IsChecked;
        Console.WriteLine($"  [Mac Checkbox] State changed via NSButton → {(IsChecked ? "CHECKED" : "unchecked")}");
    }
}
