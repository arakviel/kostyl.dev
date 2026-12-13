// SortedDictionary: обхід завжди в порядку ключів
SortedDictionary<string, int> stock = new SortedDictionary<string, int>
{
    ["груша"] = 2,
    ["ананас"] = 5,
    ["банан"] = 3
};

stock["вишня"] = 7;
stock.Remove("банан");

foreach (var (name, count) in stock)
{
    Console.WriteLine($"{name}: {count}");
}

Console.WriteLine(stock.TryGetValue("груша", out int pears) ? pears : 0);
