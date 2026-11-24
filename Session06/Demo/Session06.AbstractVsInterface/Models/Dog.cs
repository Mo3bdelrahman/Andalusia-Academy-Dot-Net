namespace Session06.AbstractVsInterface.Models;

// One base class + any number of interfaces. The base class comes first.
public class Dog : Animal, IJsonExportable
{
    public Dog(string name) : base(name)
    {
    }

    public override string MakeSound() => "Woof";

    public string ToJson() => $$"""{ "type": "dog", "name": "{{Name}}" }""";
}
