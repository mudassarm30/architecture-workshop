namespace FactoryMethodDemo;

public class PushNotificationService : NotificationService
{
    protected override INotifier CreateNotifier() => new PushNotifier();
}
