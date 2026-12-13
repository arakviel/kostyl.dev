// Рівень 4. Власний перебір рядків тексту з номерами
string log = "INFO запуск\nERROR немає файлу\r\nINFO повтор\n\nERROR тайм-аут";

int errors = 0;

foreach (var line in new Lines(log))
{
    if (line.Text.StartsWith("ERROR"))
    {
        errors++;
        Console.WriteLine($"{line.Number}: {line.Text["ERROR ".Length..]}");
    }
}

Console.WriteLine($"помилок: {errors}");

readonly ref struct Line(int number, ReadOnlySpan<char> text)
{
    public int Number { get; } = number;

    public ReadOnlySpan<char> Text { get; } = text;
}

ref struct Lines(ReadOnlySpan<char> text)
{
    private ReadOnlySpan<char> _rest = text;
    private int _number = 0;

    public Line Current { get; private set; }

    public Lines GetEnumerator() => this;

    public bool MoveNext()
    {
        if (_rest.IsEmpty)
        {
            return false;
        }

        int end = _rest.IndexOf('\n');
        ReadOnlySpan<char> line = end < 0 ? _rest : _rest[..end];
        _rest = end < 0 ? [] : _rest[(end + 1)..];

        Current = new Line(++_number, line.TrimEnd('\r'));
        return true;
    }
}
