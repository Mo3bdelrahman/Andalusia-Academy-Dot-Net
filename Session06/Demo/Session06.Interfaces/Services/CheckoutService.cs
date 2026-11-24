using Session06.Interfaces.Payments;

namespace Session06.Interfaces.Services;

// Depends only on the contract, never on Stripe or PayPal.
public static class CheckoutService
{
    public static void Checkout(IPaymentProcessor processor, decimal amount)
    {
        bool ok = processor.ProcessPayment(amount);
        Console.WriteLine($"  → {processor.ProviderName}: {(ok ? "✅ paid" : "❌ declined")}");
    }
}
