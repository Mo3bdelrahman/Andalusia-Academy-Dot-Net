namespace Session06.Interfaces.Payments;

// A contract: what a payment processor can do, not how.
public interface IPaymentProcessor
{
    bool ProcessPayment(decimal amount);
    void Refund(decimal amount);
    string ProviderName { get; }
}
