namespace FactoryMethodDemo;

public class EmailNotificationService : NotificationService
{
    protected override INotifier CreateNotifier() => new EmailNotifier();
}
