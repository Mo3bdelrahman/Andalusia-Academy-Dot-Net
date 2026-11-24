namespace Session06.CommonInterfaces.Models;

// IComparable<Student>: gives students a natural order (by GPA).
public class Student : IComparable<Student>
{
    public required string Name { get; set; }   // required: avoids warning CS8618
    public double GPA { get; set; }

    // Negative: this comes first. 0: same. Positive: other comes first.
    // Student? matches the interface (Student without ? → warning CS8767).
    public int CompareTo(Student? other)
    {
        if (other is null)
        {
            return 1;   // convention: null sorts first
        }

        return GPA.CompareTo(other.GPA);
    }

    public override string ToString() => $"{Name} ({GPA:F1})";
}

// No IComparable: List.Sort() doesn't know how to order these.
public class Course
{
    public string Title { get; set; } = "";
}
