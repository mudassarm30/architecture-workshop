namespace FactoryMethodDemo;

public class EmailNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"[EMAIL] Sending via SmtpClient: \"{message}\"");
    }
}
