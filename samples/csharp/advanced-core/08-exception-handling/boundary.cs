// Один рівень обробки на межі програми: повідомлення та код виходу
try
{
    Checkout(0);
    return 0;
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"помилка введення: {ex.Message}");
    return 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"внутрішня помилка: {ex}");
    return 2;
}

static void Checkout(int items)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(items);
    Console.WriteLine($"оформлено товарів: {items}");
}
