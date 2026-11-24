namespace Session06.Interfaces.Payments;

// A test double: no real money moves. Useful in unit tests later.
public class FakeProcessor : IPaymentProcessor
{
    public string ProviderName => "Fake";

    public bool ProcessPayment(decimal amount)
    {
        Console.WriteLine($"(fake) pretending to charge ${amount:F2}");
        return amount <= 100;   // pretend big payments are declined
    }

    public void Refund(decimal amount)
    {
    }
}
