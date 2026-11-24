namespace Session06.AbstractVsInterface.Models;

// IS-A with shared state: every animal has a Name and the same constructor.
public abstract class Animal
{
    public string Name { get; }

    protected Animal(string name) => Name = name;

    public abstract string MakeSound();

    public string Describe() => $"{Name} the {GetType().Name} says {MakeSound()}";
}
