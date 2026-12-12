// Текст у перелічення: Parse, TryParse і перевірка IsDefined
Console.WriteLine(Enum.Parse<OrderStatus>("Paid"));

bool parsed = Enum.TryParse("42", out OrderStatus odd);
Console.WriteLine($"TryParse(\"42\"): {parsed}, {odd}");

string[] inputs = ["shipped", "42", "lost"];

foreach (string input in inputs)
{
    bool found = Enum.TryParse(input, ignoreCase: true, out OrderStatus status);

    if (found && Enum.IsDefined(status))
    {
        Console.WriteLine($"{input}: {status}");
    }
    else
    {
        Console.WriteLine($"{input}: невідомий статус");
    }
}

foreach (OrderStatus value in Enum.GetValues<OrderStatus>())
{
    Console.Write($"{(int)value}={value} ");
}

Console.WriteLine();

enum OrderStatus
{
    New,
    Paid,
    Shipped,
    Delivered
}
