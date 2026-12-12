// Конструктор, властивість і метод: оголошення окремо від реалізації
Person person = new Person("  Олена  ");
Console.WriteLine($"[{person.Name}]");
Console.WriteLine(person.Greet());

// частина з оголошеннями
partial class Person
{
    public partial Person(string name);

    public partial string Name { get; set; }

    public partial string Greet();
}

// частина з реалізаціями
partial class Person
{
    public partial Person(string name)
    {
        Name = name;
    }

    public partial string Name
    {
        get => field;
        set => field = value.Trim();
    } = "";

    public partial string Greet() => $"Вітаю, {Name}!";
}
