// Практичне завдання 1: калькулятор рядків «a op b» з трьома видами помилок і кодом виходу
string[] lines = ["12 + 30", "7 / 0", "9 * x", "5 % 2", "2147483647 + 1", "8 -"];
int failures = 0;

foreach (string line in lines)
{
    try
    {
        Console.WriteLine($"{line} = {Calculate(line)}");
    }
    catch (DivideByZeroException)
    {
        failures++;
        Console.WriteLine($"{line}: ділення на нуль");
    }
    catch (FormatException ex)
    {
        failures++;
        Console.WriteLine($"{line}: {ex.Message}");
    }
    catch (OverflowException)
    {
        failures++;
        Console.WriteLine($"{line}: результат не вміщується в int");
    }
    catch (NotSupportedException ex)
    {
        failures++;
        Console.WriteLine($"{line}: {ex.Message}");
    }
}

Console.WriteLine($"помилок: {failures} з {lines.Length}");
return failures == 0 ? 0 : 1;

static int Calculate(string line)
{
    string[] parts = line.Split(' ');
    if (parts.Length != 3)
    {
        throw new FormatException($"очікується «число оператор число», отримано {parts.Length} частин");
    }
    int a = int.Parse(parts[0]);
    int b = int.Parse(parts[2]);
    return parts[1] switch
    {
        "+" => checked(a + b),
        "-" => checked(a - b),
        "*" => checked(a * b),
        "/" => a / b,
        _ => throw new NotSupportedException($"оператор '{parts[1]}' не підтримується"),
    };
}
