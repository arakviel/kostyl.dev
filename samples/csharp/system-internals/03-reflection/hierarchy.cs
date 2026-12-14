// Базові типи та інтерфейси
#:property PublishAot=false

for (Type? type = typeof(Dog); type is not null; type = type.BaseType)
{
    Console.Write($"{type.Name} ");
}

Console.WriteLine();
Console.WriteLine(string.Join(", ", typeof(Dog).GetInterfaces().Select(i => i.Name)));
Console.WriteLine(typeof(Dog).IsAssignableTo(typeof(Animal)));
Console.WriteLine(typeof(Animal).IsAssignableTo(typeof(Dog)));
Console.WriteLine(typeof(Dog).IsAssignableTo(typeof(IComparable)));
Console.WriteLine(typeof(Dog).IsSubclassOf(typeof(Animal)));

class Animal : IComparable
{
    public int CompareTo(object? other) => 0;
}

class Dog : Animal, IDisposable
{
    public void Dispose()
    {
    }
}
