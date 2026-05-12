namespace FactoryMethodDemo;

public class SmsNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"[SMS]   Sending via TwilioApi: \"{message}\"");
    }
}
