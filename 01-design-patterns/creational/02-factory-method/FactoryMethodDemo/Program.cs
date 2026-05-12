using FactoryMethodDemo;

Console.WriteLine("=== NAIVE — if/else branch per channel ===\n");

var emailService = new NaiveNotificationService("email");
var smsService   = new NaiveNotificationService("sms");

emailService.Send("Your order has been placed.");
smsService.Send("Your OTP is 482910.");

Console.WriteLine("\nProblem: Adding 'push' or 'slack' means editing NaiveNotificationService.");
Console.WriteLine("Every change risks breaking existing channels.\n");

// ─────────────────────────────────────────────────────────────
Console.WriteLine("=== FACTORY METHOD — Open/Closed, no modification needed ===\n");

// Client code works against the abstract creator type
// It never calls 'new EmailNotifier()' or 'new SmsNotifier()' directly
NotificationService service;

service = new EmailNotificationService();
service.Notify("Your order has been placed.");

service = new SmsNotificationService();
service.Notify("Your OTP is 482910.");

// ─────────────────────────────────────────────────────────────
Console.WriteLine("\n=== EXTENSION — Adding Push without touching existing code ===\n");

// PushNotifier and PushNotificationService are new files — nothing existing was modified
service = new PushNotificationService();
service.Notify("You have a new message.");

Console.WriteLine("\nAll three channels work. Zero changes to existing classes.");
