// Власний ref struct із підтримкою foreach: слова без виділення пам'яті
long start = GC.GetAllocatedBytesForCurrentThread();
int count = 0;
int longest = 0;

foreach (ReadOnlySpan<char> word in new Words("  кіт  і   гіпопотам "))
{
    count++;
    longest = Math.Max(longest, word.Length);
}

long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"слів: {count}, найдовше: {longest}, виділено: {bytes}");

foreach (ReadOnlySpan<char> word in new Words("раз два"))
{
    Console.Write($"<{word}>");
}

Console.WriteLine();

ref struct Words(ReadOnlySpan<char> text)
{
    private ReadOnlySpan<char> _rest = text;

    public ReadOnlySpan<char> Current { get; private set; }

    public Words GetEnumerator() => this;

    public bool MoveNext()
    {
        _rest = _rest.TrimStart(' ');

        if (_rest.IsEmpty)
        {
            return false;
        }

        int space = _rest.IndexOf(' ');
        int length = space < 0 ? _rest.Length : space;

        Current = _rest[..length];
        _rest = _rest[length..];
        return true;
    }
}
