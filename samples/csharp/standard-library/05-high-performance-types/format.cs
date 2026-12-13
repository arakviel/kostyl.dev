// Форматування в готовий буфер без проміжних рядків
Span<char> buffer = stackalloc char[32];

int number = 1234567;

if (number.TryFormat(buffer, out int written))
{
    Console.WriteLine($"{written} символів: {buffer[..written]}");
}

int position = 0;
"№".CopyTo(buffer);
position += 1;

number.TryFormat(buffer[position..], out written, "D9");
position += written;

string result = new(buffer[..position]);
Console.WriteLine(result);

Span<char> tiny = stackalloc char[3];
bool fits = number.TryFormat(tiny, out written);
Console.WriteLine($"вмістилось у 3 символи: {fits}, записано {written}");
