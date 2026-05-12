namespace AbstractFactoryDemo;

// The Abstract Factory
// Declares a creation method for EACH abstract product.
// Any class implementing this interface promises to produce
// a CONSISTENT FAMILY of products (all Windows, or all Mac — never mixed).
public interface IUIFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}
