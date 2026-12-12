// Через інтерфейс члени класу, яких у ньому немає, не видно
INamed named = new Student();
Console.WriteLine(named.Course);

interface INamed
{
    string Name { get; }
}

class Student : INamed
{
    public string Name => "Олена";

    public int Course => 2;
}
