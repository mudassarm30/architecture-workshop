namespace FactoryMethodDemo;

// Product interface — what every notifier must be able to do
public interface INotifier
{
    void Send(string message);
}
