// Session 06 · Demo 2 · Abstract Classes  (notes §4)
// Run: dotnet run --project Session06.AbstractClasses

using Session06.AbstractClasses.Notifications;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 06 · Abstract Classes ===\n");

// ===== 4.1 An abstract class can't be created (notes §4.1) =====
Console.WriteLine("--- 4.1 new on an abstract class ---");
// var n = new Notification("bob@example.com", "Hi");
//   error CS0144: Cannot create an instance of the abstract type or interface 'Notification'
Notification n = new EmailNotification("bob@example.com", "Hi");   // ✅ a derived object
Console.WriteLine($"Variable type: Notification, object type: {n.GetType().Name}");
Console.WriteLine();

// ===== 4.3 Abstract and concrete members (notes §4.3) =====
// A class that forgets Send():
//   error CS0534: 'FaxNotification' does not implement inherited abstract member 'Notification.Send()'
Console.WriteLine("--- 4.3 One object: shared Log(), own Send() ---");
n.Log();    // concrete: written once in Notification
n.Send();   // abstract: EmailNotification's override runs
Console.WriteLine();

// ===== 4.4 Using abstract classes (notes §4.4) =====
Console.WriteLine("--- 4.4 A list of Notification ---");
List<Notification> queue = new List<Notification>
{
    new EmailNotification("alice@example.com", "Welcome!"),
    new SmsNotification("+1234567890", "Your code: 9876")
};

foreach (var item in queue)
{
    item.Log();    // concrete: the same method for both
    item.Send();   // abstract: dispatched to the right override
}
Console.WriteLine();

// ===== 4.5 Adding a new type (notes §4.5) =====
Console.WriteLine("--- 4.5 Add PushNotification: same loop ---");
// 🆕 Collection expression (C# 12): [ ... ] instead of new List<...> { ... }
List<Notification> all = [.. queue, new PushNotification("Sara", "Build passed ✅")];

foreach (var item in all)
{
    item.Send();
}

Console.WriteLine("\nDone. Next: Session06.Interfaces");
