// IComparer<T> — окремий об'єкт із власним порядком, клас Student не змінюється
List<Student> students = [new("Павло", 78), new("Олена", 91), new("Андрій", 84)];

students.Sort(new ByName());
Console.WriteLine(string.Join("; ", students));

students.Sort(new ByScoreDescending());
Console.WriteLine(string.Join("; ", students));

class Student
{
    public string Name { get; }

    public int Score { get; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }

    public override string ToString() => $"{Name}: {Score}";
}

class ByName : IComparer<Student>
{
    public int Compare(Student? left, Student? right) => string.CompareOrdinal(left?.Name, right?.Name);
}

class ByScoreDescending : IComparer<Student>
{
    public int Compare(Student? left, Student? right) => (right?.Score ?? 0).CompareTo(left?.Score ?? 0);
}
