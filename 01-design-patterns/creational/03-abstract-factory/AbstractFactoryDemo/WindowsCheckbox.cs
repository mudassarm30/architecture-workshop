namespace AbstractFactoryDemo;

// Concrete Product B1 — Windows family
public class WindowsCheckbox : ICheckbox
{
    public bool IsChecked { get; private set; }

    public void Render()
        => Console.WriteLine($"  [Windows Checkbox] Square, Win32 tick mark — {(IsChecked ? "CHECKED" : "unchecked")}");

    public void Toggle()
    {
        IsChecked = !IsChecked;
        Console.WriteLine($"  [Windows Checkbox] State changed → {(IsChecked ? "CHECKED" : "unchecked")}");
    }
}
