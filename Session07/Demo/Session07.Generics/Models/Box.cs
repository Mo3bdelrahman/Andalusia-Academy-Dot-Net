namespace Session07.Generics.Models;

// T is a placeholder: Box<int>, Box<string>... each is its own type.
public class Box<T>
{
    public T Value { get; private set; }

    public Box(T value) => Value = value;

    public override string ToString() => $"Box<{typeof(T).Name}>({Value})";
}
