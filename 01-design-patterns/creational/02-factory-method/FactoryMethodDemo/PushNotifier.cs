namespace FactoryMethodDemo;

public class PushNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"[PUSH]  Sending via FirebaseCloudMessaging: \"{message}\"");
    }
}
