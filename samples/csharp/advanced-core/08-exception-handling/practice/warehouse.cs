// Рівень 2. Ієрархія помилок складу
Dictionary<string, int> stock = new() { ["чай"] = 5, ["кава"] = 3, ["цукор"] = 0 };

Order("чай", 2);
Order("кава", 10);
Order("какао", 1);
Order("цукор", 1);

void Order(string item, int count)
{
    try
    {
        Take(item, count);
        Console.WriteLine($"{item}: відвантажено {count}");
    }
    catch (OutOfStockException ex) when (ex.Available > 0)
    {
        Console.WriteLine($"{item}: є лише {ex.Available}");
    }
    catch (OutOfStockException)
    {
        Console.WriteLine($"{item}: закінчився");
    }
    catch (OrderException ex)
    {
        Console.WriteLine($"{item}: {ex.Message}");
    }
}

void Take(string item, int count)
{
    if (!stock.TryGetValue(item, out int available))
    {
        throw new OrderException("немає в каталозі");
    }

    if (available < count)
    {
        throw new OutOfStockException(available);
    }

    stock[item] = available - count;
}

class OrderException : Exception
{
    public OrderException(string message) : base(message) { }
}

class OutOfStockException : OrderException
{
    public OutOfStockException(int available) : base("недостатньо на складі") => Available = available;

    public int Available { get; }
}
