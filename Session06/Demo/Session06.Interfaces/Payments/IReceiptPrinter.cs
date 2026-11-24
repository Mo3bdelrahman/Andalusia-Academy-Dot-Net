namespace Session06.Interfaces.Payments;

// C# 8+: an interface can have default methods and static members.
public interface IReceiptPrinter
{
    static int Printed;   // static field: allowed (instance fields are not)

    string FormatReceipt(decimal amount);   // must be implemented

    // Default method: has a body; classes get it without writing it.
    void PrintReceipt(decimal amount)
    {
        Printed++;
        Console.WriteLine($"Receipt #{Printed}: {FormatReceipt(amount)}");
    }
}

public class SimpleReceipt : IReceiptPrinter
{
    public string FormatReceipt(decimal amount) => $"Paid ${amount:F2}";
}
