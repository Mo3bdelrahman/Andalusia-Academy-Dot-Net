namespace Session08.DependencyInjection.Lifetimes;

// Each object gets a number when it is created, so you can see when the container makes a new one.
public abstract class Counted
{
    private static readonly Dictionary<Type, int> _created = [];

    protected Counted()
    {
        _created[GetType()] = _created.GetValueOrDefault(GetType()) + 1;
        Number = _created[GetType()];
    }

    public int Number { get; }

    public override string ToString() => $"#{Number}";
}

public class SingletonClock : Counted { }   // registered with AddSingleton
public class ScopedCart : Counted { }       // registered with AddScoped
public class TransientId : Counted { }      // registered with AddTransient

// A Singleton that asks for a Scoped service: the captive dependency trap (notes §6.5).
public class CaptiveCache : Counted
{
    public CaptiveCache(ScopedCart cart)
    {
        Cart = cart;
    }

    public ScopedCart Cart { get; }
}
