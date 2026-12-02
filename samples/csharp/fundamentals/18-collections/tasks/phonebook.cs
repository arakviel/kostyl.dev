Dictionary<string, string> book = new()
{
    ["Олена"] = "050-111-22-33",
    ["Тарас"] = "067-444-55-66",
};

foreach (string name in new[] { "Тарас", "Марта", "Олена" })
{
    if (book.TryGetValue(name, out string? phone))
    {
        Console.WriteLine($"{name}: {phone}");
    }
    else
    {
        Console.WriteLine($"{name}: у довіднику немає");
    }
}
