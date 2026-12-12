// bool? має три стани: так, ні, невідомо
bool?[] values = [true, false, null];

Console.WriteLine("a      b      a & b  a | b");
foreach (bool? a in values)
{
    foreach (bool? b in values)
    {
        Console.WriteLine($"{Show(a),-7}{Show(b),-7}{Show(a & b),-7}{Show(a | b)}");
    }
}

bool? unknown = null;
Console.WriteLine($"!unknown: {Show(!unknown)}");
Console.WriteLine($"unknown == true: {unknown == true}");
Console.WriteLine($"unknown ?? false: {unknown ?? false}");

string Show(bool? value) => value?.ToString() ?? "null";
