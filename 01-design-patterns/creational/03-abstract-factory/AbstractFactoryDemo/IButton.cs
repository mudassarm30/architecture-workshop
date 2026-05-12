namespace AbstractFactoryDemo;

// Abstract Product A
// Defines the contract every button must fulfil,
// regardless of which platform (family) creates it.
public interface IButton
{
    void Render();
    void OnClick(Action handler);
}
