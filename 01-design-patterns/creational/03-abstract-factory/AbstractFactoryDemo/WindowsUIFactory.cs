namespace AbstractFactoryDemo;

// Concrete Factory 1 — Windows family
// This class is the GUARANTEE: every product it creates is Windows-flavoured.
// It is IMPOSSIBLE for this factory to accidentally produce a MacCheckbox.
public class WindowsUIFactory : IUIFactory
{
    public IButton CreateButton() => new WindowsButton();
    public ICheckbox CreateCheckbox() => new WindowsCheckbox();
}
