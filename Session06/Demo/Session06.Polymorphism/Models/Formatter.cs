namespace Session06.Polymorphism.Models;

// Overloading: same name, different parameter types (Session 04 §3.3).
// The compiler picks one at compile time from the argument type.
public static class Formatter
{
    public static string Show(int value) => $"int    → {value}";
    public static string Show(double value) => $"double → {value:F2}";
    public static string Show(string value) => $"string → \"{value}\"";
}
