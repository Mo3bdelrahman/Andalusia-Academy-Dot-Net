namespace Session06.AbstractClasses.Notifications;

// abstract: only a base type. new Notification(...) does not compile.
public abstract class Notification
{
    public string Recipient { get; set; }
    public string Message { get; set; }

    // protected: only derived classes call it, through : base(...).
    protected Notification(string recipient, string message)
    {
        Recipient = recipient;
        Message = message;
    }

    // Abstract property: each channel says its own name.
    public abstract string Channel { get; }

    // Abstract method: no body, every derived class must override it.
    public abstract void Send();

    // Concrete method: written once, shared by all derived classes.
    public void Log()
    {
        Console.WriteLine($"[LOG] Sending to {Recipient} by {Channel}: {Message}");
    }
}
