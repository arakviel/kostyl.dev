// Віртуальний виклик у конструкторі потрапляє в похідний клас, який ще не готовий
Student student = new Student("ІПЗ-21");
Console.WriteLine($"після створення:        {student.Describe()}");

class Person
{
    public Person()
    {
        Console.WriteLine($"у конструкторі Person:  {Describe()}");
    }

    public virtual string Describe() => "людина";
}

class Student : Person
{
    private readonly string _role = "студент";
    private readonly string _group;

    public Student(string group) => _group = group;

    public override string Describe() => $"{_role}, група [{_group}]";
}
