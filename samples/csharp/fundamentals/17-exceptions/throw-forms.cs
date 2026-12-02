using System.Globalization;

// Усі форми throw: new, throw expression (throw-вираз), повторне генерування, обгортання
Console.WriteLine("1. throw new");
try
{
    SetAge(-5);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"   {ex.GetType().Name}: {ex.Message}");
}

Console.WriteLine("2. throw-вираз після ??");
string? name = null;
try
{
    string checkedName = name ?? throw new ArgumentNullException(nameof(name));
    Console.WriteLine(checkedName);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"   {ex.Message}");
}

Console.WriteLine("3. обгортання: InnerException зберігає причину");
try
{
    LoadPort("80x");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"   {ex.Message}");
    Console.WriteLine($"   причина: {ex.InnerException!.GetType().Name}: {ex.InnerException.Message}");
}

Console.WriteLine("4. throw; у catch: частково обробили і передали далі");
try
{
    try
    {
        _ = int.Parse("x");
    }
    catch (FormatException)
    {
        Console.WriteLine("   внутрішній catch: записали в журнал");
        throw;
    }
}
catch (FormatException ex)
{
    Console.WriteLine($"   зовнішній catch: {ex.GetType().Name}");
}

static void SetAge(int age)
{
    if (age < 0)
    {
        throw new ArgumentOutOfRangeException(nameof(age), age, "вік не може бути від'ємним");
    }
}

static int LoadPort(string text)
{
    try
    {
        return int.Parse(text, CultureInfo.InvariantCulture);
    }
    catch (FormatException ex)
    {
        throw new InvalidOperationException($"у конфігурації порт '{text}' — не число", ex);
    }
}
