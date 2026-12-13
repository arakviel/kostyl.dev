// Опис значення невідомого типу
object?[] values = [7, -2, "", "код", true, null, 1.5];

foreach (object? value in values)
{
    Console.WriteLine(value switch
    {
        null => "null",
        int and < 0 => "від'ємне ціле",
        int => "ціле",
        string { Length: 0 } => "порожній рядок",
        string text => $"рядок із {text.Length} символів",
        bool flag => $"логічне {flag}",
        _ => value.GetType().Name
    });
}
