namespace Session06.Interfaces.Payments;

// Two interfaces, separated by commas. Every member of both must be here.
public class StripeProcessor : IPaymentProcessor, ILoggable
{
    public string ProviderName => "Stripe";

    public bool ProcessPayment(decimal amount)
    {
        LogActivity($"charge {amount:F2}");
        Console.WriteLine($"Processing ${amount:F2} via Stripe");
        return true;
    }

    public void Refund(decimal amount) => Console.WriteLine($"Refunding ${amount:F2} via Stripe");

    public void LogActivity(string action) => Console.WriteLine($"[Stripe] {action}");
}
