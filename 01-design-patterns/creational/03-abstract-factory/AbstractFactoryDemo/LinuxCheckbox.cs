namespace AbstractFactoryDemo;

// Concrete Product B3 — Linux family (GTK style)
public class LinuxCheckbox : ICheckbox
{
    public bool IsChecked { get; private set; }

    public void Render()
        => Console.WriteLine($"  [Linux Checkbox] GTK3 check button, system theme — {(IsChecked ? "CHECKED" : "unchecked")}");

    public void Toggle()
    {
        IsChecked = !IsChecked;
        Console.WriteLine($"  [Linux Checkbox] GTK 'toggled' signal fired → {(IsChecked ? "CHECKED" : "unchecked")}");
    }
}
