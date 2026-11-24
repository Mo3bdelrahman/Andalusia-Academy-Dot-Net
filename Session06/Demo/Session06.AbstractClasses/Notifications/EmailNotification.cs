namespace Session06.AbstractClasses.Notifications;

public class EmailNotification : Notification
{
    public EmailNotification(string recipient, string message) : base(recipient, message)
    {
    }

    public override string Channel => "Email";

    public override void Send() => Console.WriteLine($"Email to {Recipient}: {Message}");
}
