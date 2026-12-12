// Sort не знає, як порівнювати власні об'єкти
List<Student> students = [new Student("Олена", 91), new Student("Павло", 78)];

try
{
    students.Sort();
}
catch (InvalidOperationException error)
{
    Console.WriteLine(error.Message);
    Console.WriteLine(error.InnerException?.Message);
}

class Student
{
    public string Name { get; }

    public int Score { get; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }
}
