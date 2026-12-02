// Розв'язок «Спробуйте: перевірка аргументів»
foreach (double radius in new[] { 2.0, 0, -1.5, double.NaN })
{
    try
    {
        Console.WriteLine($"r = {radius}: S = {Area(radius):F2}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"r = {radius}: {ex.GetType().Name}, параметр {ex.ParamName}");
    }
}

static double Area(double radius)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
    return Math.PI * radius * radius;
}
