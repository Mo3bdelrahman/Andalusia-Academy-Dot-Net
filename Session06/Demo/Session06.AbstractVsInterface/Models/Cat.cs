namespace Session06.AbstractVsInterface.Models;

// An Animal that does NOT have the export capability.
public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override string MakeSound() => "Meow";
}
