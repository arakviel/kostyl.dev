// Первинний конструктор передає аргументи базовому класу в заголовку
Student student = new Student("Тарас", 3);
Console.WriteLine($"{student.Name}, {student.Course} курс");

class Person(string name)
{
    public string Name { get; } = name;
}

class Student(string name, int course) : Person(name)
{
    public int Course { get; } = course;
}
