namespace Session06.AbstractVsInterface.Models;

// Not an Animal at all, but it CAN export to JSON too.
public class Car : IJsonExportable
{
    public string Model { get; }

    public Car(string model) => Model = model;

    public string ToJson() => $$"""{ "type": "car", "model": "{{Model}}" }""";
}
