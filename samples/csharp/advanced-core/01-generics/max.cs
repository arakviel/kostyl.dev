// Обмеження дозволяє викликати CompareTo
Console.WriteLine(Max(3, 7));
Console.WriteLine(Max("яблуко", "банан"));
Console.WriteLine(Max(new Student("Олена", 91), new Student("Павло", 78)));

static T Max<T>(T left, T right) where T : IComparable<T> =>
    left.CompareTo(right) >= 0 ? left : right;

record Student(string Name, int Score) : IComparable<Student>
{
    public int CompareTo(Student? other) => other is null ? 1 : Score.CompareTo(other.Score);
}
