// is not: відсікаємо невдалий випадок і далі працюємо зі змінною
Print(7);
Print("сім");
Print(null);

static void Print(object? value)
{
    if (value is not int number)
    {
        Console.WriteLine("очікується ціле число");
        return;
    }

    Console.WriteLine($"квадрат: {number * number}");
}
