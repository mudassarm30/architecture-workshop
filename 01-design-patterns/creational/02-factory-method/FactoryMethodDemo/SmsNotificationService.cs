namespace FactoryMethodDemo;

public class SmsNotificationService : NotificationService
{
    protected override INotifier CreateNotifier() => new SmsNotifier();
}
