namespace FactoryMethodDemo;

// Creator — declares the factory method
// Business logic (Notify) works against INotifier, not any concrete class
public abstract class NotificationService
{
    // The factory method — subclasses decide what to create
    protected abstract INotifier CreateNotifier();

    // Business logic that uses the product — never changes regardless of channel
    public void Notify(string message)
    {
        var notifier = CreateNotifier();
        Console.Write("  [Service] Preparing message... ");
        notifier.Send(message);
    }
}
