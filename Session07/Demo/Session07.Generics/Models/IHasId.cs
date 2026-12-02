namespace Session07.Generics.Models;

// Used as a constraint: "T must have an Id".
public interface IHasId
{
    int Id { get; }
}

public class User : IHasId
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public override string ToString() => $"User #{Id} {Name}";
}

public class Product : IHasId
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public override string ToString() => $"Product #{Id} {Title}";
}
