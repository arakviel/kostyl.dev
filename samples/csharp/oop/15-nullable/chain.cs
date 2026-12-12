// ?. проходить ланцюжком об'єктів, а з C# 14 через нього можна й присвоювати
Employee director = new Employee("Ганна");
Employee lead = new Employee("Борис") { Manager = director };
Employee junior = new Employee("Віра") { Manager = lead };

Console.WriteLine(junior.Manager?.Manager?.Name ?? "немає");
Console.WriteLine(director.Manager?.Manager?.Name ?? "немає");

junior.Manager?.Bonus += NextBonus();
director.Manager?.Bonus += NextBonus();
Console.WriteLine($"{lead.Name}: {lead.Bonus}");

director.Manager ??= new Employee("Рада директорів");
Console.WriteLine(director.Manager.Name);

decimal NextBonus()
{
    Console.WriteLine("NextBonus() викликано");
    return 700;
}

class Employee
{
    public Employee(string name) => Name = name;

    public string Name { get; }

    public decimal Bonus { get; set; }

    public Employee? Manager { get; set; }
}
