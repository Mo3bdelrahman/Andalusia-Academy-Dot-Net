namespace Session06.AbstractClasses.Notifications;

public class SmsNotification : Notification
{
    public SmsNotification(string recipient, string message) : base(recipient, message)
    {
    }

    public override string Channel => "SMS";

    public override void Send() => Console.WriteLine($"SMS to {Recipient}: {Message}");
}
