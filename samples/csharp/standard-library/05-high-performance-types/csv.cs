// Розбір рядка без проміжних рядків
string line = "Олена;91;84;77";

// вручну: шукаємо роздільник і відрізаємо
ReadOnlySpan<char> rest = line;
int separator = rest.IndexOf(';');
ReadOnlySpan<char> name = rest[..separator];
rest = rest[(separator + 1)..];

int total = 0;
int count = 0;

while (!rest.IsEmpty)
{
    separator = rest.IndexOf(';');
    ReadOnlySpan<char> part = separator < 0 ? rest : rest[..separator];

    total += int.Parse(part);
    count++;

    rest = separator < 0 ? [] : rest[(separator + 1)..];
}

Console.WriteLine($"{name}: {total} за {count}");

// готовий перебір частин (.NET 9): кожна частина — діапазон
ReadOnlySpan<char> source = line;

foreach (Range range in source.Split(';'))
{
    ReadOnlySpan<char> part = source[range];
    Console.Write($"[{part}]");
}

Console.WriteLine();

Span<Range> ranges = stackalloc Range[8];
int found = source.Split(ranges, ';');
Console.WriteLine($"частин: {found}, друга: {source[ranges[1]]}");
