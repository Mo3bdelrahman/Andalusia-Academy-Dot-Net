// Session 06 · Demo 3 · Interfaces  (notes §5)
// Run: dotnet run --project Session06.Interfaces

using Session06.Interfaces.Payments;
using Session06.Interfaces.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 06 · Interfaces ===\n");

// ===== 5.2 Defining & implementing an interface (notes §5.2) =====
Console.WriteLine("--- 5.2 Use a class through its interface ---");
IPaymentProcessor processor = new StripeProcessor();   // variable type: the interface
Console.WriteLine($"Provider: {processor.ProviderName}");
processor.Refund(10m);
// new IPaymentProcessor()  → error CS0144: Cannot create an instance of the abstract type or interface 'IPaymentProcessor'
// A class that skips Refund:
//   error CS0535: 'HalfProcessor' does not implement interface member 'IPaymentProcessor.Refund(decimal)'
Console.WriteLine();

// ===== 5.3 Implementing multiple interfaces (notes §5.3) =====
Console.WriteLine("--- 5.3 One object, two interfaces ---");
var stripe = new StripeProcessor();
IPaymentProcessor asPayment = stripe;
ILoggable asLoggable = stripe;
Console.WriteLine($"stripe is IPaymentProcessor → {stripe is IPaymentProcessor}");
Console.WriteLine($"stripe is ILoggable         → {stripe is ILoggable}");
asLoggable.LogActivity("viewed through ILoggable");
// asLoggable.Refund(5m);  → error CS1061: 'ILoggable' does not contain a definition for 'Refund'
Console.WriteLine($"PayPal is ILoggable         → {new PayPalProcessor() is ILoggable}");
Console.WriteLine();

// ===== 5.4 Programming to the interface (notes §5.4) =====
Console.WriteLine("--- 5.4 Checkout works with any processor ---");
CheckoutService.Checkout(new StripeProcessor(), 99.99m);
CheckoutService.Checkout(new PayPalProcessor(), 49.50m);
CheckoutService.Checkout(new FakeProcessor(), 250m);
Console.WriteLine();

// ===== 5.5 Default methods & static members (notes §5.5) =====
Console.WriteLine("--- 5.5 Default interface method ---");
IReceiptPrinter printer = new SimpleReceipt();
printer.PrintReceipt(99.99m);
printer.PrintReceipt(49.50m);
Console.WriteLine($"IReceiptPrinter.Printed = {IReceiptPrinter.Printed}");
// new SimpleReceipt().PrintReceipt(1m);
//   error CS1061: 'SimpleReceipt' does not contain a definition for 'PrintReceipt'
//   (a default method is only reachable through the interface type)

Console.WriteLine("\nDone. Next: Session06.AbstractVsInterface");
