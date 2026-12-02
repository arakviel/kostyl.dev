// Dictionary<TKey, TValue>: створення, читання, запис, видалення, обхід
Dictionary<string, int> stock = new()
{
    ["яблука"] = 12,
    ["груші"] = 7,
};
stock.Add("сливи", 20);
stock["яблука"] = 15;          // індексатор перезаписує
stock["вишні"] = 3;            // індексатор додає, якщо ключа немає

Console.WriteLine($"Count = {stock.Count}, stock[\"груші\"] = {stock["груші"]}");

if (stock.TryGetValue("сливи", out int plums))
{
    Console.WriteLine($"сливи: {plums}");
}
Console.WriteLine($"TryGetValue(\"манго\") = {stock.TryGetValue("манго", out int mango)}, mango = {mango}");
Console.WriteLine($"ContainsKey(\"вишні\") = {stock.ContainsKey("вишні")}, ContainsValue(7) = {stock.ContainsValue(7)}");
Console.WriteLine($"GetValueOrDefault(\"манго\", -1) = {stock.GetValueOrDefault("манго", -1)}");

Console.WriteLine($"TryAdd(\"груші\", 100) = {stock.TryAdd("груші", 100)}, TryAdd(\"абрикоси\", 4) = {stock.TryAdd("абрикоси", 4)}");
Console.WriteLine($"Remove(\"вишні\") = {stock.Remove("вишні")}, Remove(\"вишні\") = {stock.Remove("вишні")}");

Console.WriteLine("обхід пар:");
foreach (KeyValuePair<string, int> pair in stock)
{
    Console.WriteLine($"  {pair.Key} -> {pair.Value}");
}
Console.WriteLine("деконструкція:");
foreach ((string name, int amount) in stock)
{
    Console.WriteLine($"  {name}: {amount}");
}
Console.WriteLine($"ключі: {string.Join(", ", stock.Keys)}");
Console.WriteLine($"значення: {string.Join(", ", stock.Values)}");
