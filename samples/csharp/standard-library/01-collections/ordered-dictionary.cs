// OrderedDictionary: пари в порядку, який задає програма
OrderedDictionary<string, int> menu = new OrderedDictionary<string, int>
{
    ["борщ"] = 90,
    ["вареники"] = 80,
    ["узвар"] = 30
};

menu.Remove("вареники");
menu.Add("деруни", 70);
menu.Insert(0, "хліб", 10);

foreach (var (dish, price) in menu)
{
    Console.WriteLine($"{dish}: {price}");
}

Console.WriteLine($"друга позиція: {menu.GetAt(1).Key}, номер узвару: {menu.IndexOf("узвар")}");
