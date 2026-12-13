// SortedList: ті самі пари за ключем, але з доступом за номером
SortedList<string, int> stock = new SortedList<string, int>
{
    ["груша"] = 2,
    ["ананас"] = 5,
    ["банан"] = 3
};

Console.WriteLine($"перший: {stock.Keys[0]} = {stock.Values[0]}");
Console.WriteLine($"номер ключа «банан»: {stock.IndexOfKey("банан")}");
Console.WriteLine($"останній ключ: {stock.GetKeyAtIndex(stock.Count - 1)}");
