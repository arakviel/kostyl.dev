// IComparable<T> задає природний порядок: за балом, а за рівних балів за іменем
List<Student> students = [new("Павло", 78), new("Олена", 91), new("Андрій", 78)];
students.Sort();

foreach (Student student in students)
{
    Console.WriteLine(student);
}

class Student : IComparable<Student>
{
    public string Name { get; }

    public int Score { get; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }

    public int CompareTo(Student? other)
    {
        if (other is null)
        {
            return 1;
        }

        int byScore = Score.CompareTo(other.Score);
        return byScore != 0 ? byScore : string.CompareOrdinal(Name, other.Name);
    }

    public override string ToString() => $"{Name}: {Score}";
}
