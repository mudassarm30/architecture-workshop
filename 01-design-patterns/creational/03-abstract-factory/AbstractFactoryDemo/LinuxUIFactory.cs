namespace AbstractFactoryDemo;

// Concrete Factory 3 — Linux family
// No existing code was modified to add this entire new platform.
public class LinuxUIFactory : IUIFactory
{
    public IButton CreateButton() => new LinuxButton();
    public ICheckbox CreateCheckbox() => new LinuxCheckbox();
}
