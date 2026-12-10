namespace Session09.CommonMistakes.Models;

public class Order
{
    public int Id { get; set; }
    public string Product { get; set; } = string.Empty;
    public bool IsShipped { get; set; }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

// Shared in-memory data for both controllers.
public static class Store
{
    public static readonly List<Order> Orders =
    [
        new() { Id = 1, Product = "Keyboard" },
        new() { Id = 2, Product = "Mouse" },
    ];

    private static int _nextId = 3;

    public static int NextId() => Interlocked.Increment(ref _nextId) - 1;
}
