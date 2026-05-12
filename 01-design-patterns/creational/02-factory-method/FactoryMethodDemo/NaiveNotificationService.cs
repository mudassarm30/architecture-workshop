namespace FactoryMethodDemo;

// NAIVE VERSION — hardcoded new, no abstraction
// Adding a new channel (e.g. PushNotification) means modifying this class
public class NaiveNotificationService
{
    private readonly string _channel;

    public NaiveNotificationService(string channel)
    {
        _channel = channel;
    }

    public void Send(string message)
    {
        // Every new channel adds another branch here — violates Open/Closed Principle
        if (_channel == "email")
        {
            Console.WriteLine($"[EMAIL] Sending: \"{message}\" via SmtpClient");
        }
        else if (_channel == "sms")
        {
            Console.WriteLine($"[SMS]   Sending: \"{message}\" via TwilioApi");
        }
        else
        {
            throw new NotSupportedException($"Unknown channel: {_channel}");
        }
    }
}
