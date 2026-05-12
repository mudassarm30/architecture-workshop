namespace AbstractFactoryDemo;

// Abstract Product B
// Every checkbox, regardless of platform, must support these operations.
public interface ICheckbox
{
    void Render();
    void Toggle();
    bool IsChecked { get; }
}
