namespace Session06.Interfaces.Payments;

public class PayPalProcessor : IPaymentProcessor
{
    public string ProviderName => "PayPal";

    public bool ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Processing ${amount:F2} via PayPal");
        return true;
    }

    public void Refund(decimal amount) => Console.WriteLine($"Refunding ${amount:F2} via PayPal");
}
