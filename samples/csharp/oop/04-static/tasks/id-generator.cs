Student olena = new Student("Олена");
Student taras = new Student("Тарас");
Student iryna = new Student("Ірина");

Console.WriteLine(olena.Describe());
Console.WriteLine(taras.Describe());
Console.WriteLine(iryna.Describe());
Console.WriteLine($"усього студентів: {Student.Total()}");

class Student
{
    private static int _last;
    private readonly string _id;
    private readonly string _name;

    public Student(string name)
    {
        _last++;
        _id = $"S-{_last:D3}";
        _name = name;
    }

    public string Describe() => $"{_id} {_name}";

    public static int Total() => _last;
}
