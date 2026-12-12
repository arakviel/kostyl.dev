// Порядок створення об'єкта похідного класу
Student student = new Student("Олена");

class Person
{
    private int _visits = Log.Value("поле Person", 0);

    public Person(string name)
    {
        Console.WriteLine($"тіло Person(\"{name}\")");
    }
}

class Student : Person
{
    private int _course = Log.Value("поле Student", 1);

    public Student(string name) : base(name)
    {
        Console.WriteLine("тіло Student(string)");
    }
}

static class Log
{
    public static int Value(string message, int value)
    {
        Console.WriteLine(message);
        return value;
    }
}
