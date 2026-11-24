namespace Session06.AbstractClasses.Notifications;

// Added later: the loop in Program.cs needs no change.
public class PushNotification : Notification
{
    public PushNotification(string recipient, string message) : base(recipient, message)
    {
    }

    public override string Channel => "Push";

    public override void Send() => Console.WriteLine($"Push to {Recipient}'s phone: {Message}");
}
