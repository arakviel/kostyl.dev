// Чотири способи прибрати CS8618
ByConstructor first = new ByConstructor("Ірина");
ByInitializer second = new ByInitializer();
ByRequired third = new ByRequired { Name = "Тарас" };
ByNullable fourth = new ByNullable();

Console.WriteLine($"[{first.Name}] [{second.Name}] [{third.Name}] [{fourth.Name ?? "немає"}]");

class ByConstructor
{
    public ByConstructor(string name) => Name = name;

    public string Name { get; }
}

class ByInitializer
{
    public string Name { get; set; } = "";
}

class ByRequired
{
    public required string Name { get; init; }
}

class ByNullable
{
    public string? Name { get; set; }
}
