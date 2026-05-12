namespace AbstractFactoryDemo;

// Concrete Factory 2 — macOS family
// Same guarantee: everything from here is Mac-flavoured and internally consistent.
public class MacUIFactory : IUIFactory
{
    public IButton CreateButton() => new MacButton();
    public ICheckbox CreateCheckbox() => new MacCheckbox();
}
