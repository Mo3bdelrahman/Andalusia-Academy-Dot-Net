namespace Session07.Generics.Models;

// Before generics: store anything as object, cast it back later.
public class ObjectBox
{
    public object Value { get; }

    public ObjectBox(object value) => Value = value;
}
