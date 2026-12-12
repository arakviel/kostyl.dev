// На які члени типу компілятор розкладає властивості
Person person = new Person { Name = "Олена" };
person.Age = 17;
person.Age++;
Console.WriteLine($"{person.Name}, {person.Age}");

class Person
{
    public string Name { get; init; } = "";

    public int Age
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }
}
