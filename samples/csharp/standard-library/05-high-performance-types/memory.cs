// Memory можна зберегти в полі та списку, а Span отримують з нього на місці
string text = "один два три";

List<ReadOnlyMemory<char>> words = new();
int start = 0;

for (int i = 0; i <= text.Length; i++)
{
    if (i == text.Length || text[i] == ' ')
    {
        words.Add(text.AsMemory(start, i - start));
        start = i + 1;
    }
}

foreach (ReadOnlyMemory<char> word in words)
{
    ReadOnlySpan<char> span = word.Span;
    Console.WriteLine($"{word} ({span.Length}), перша літера {span[0]}");
}

int[] storage = new int[8];
Window window = new(storage.AsMemory(2, 3));
window.Fill(5);

Console.WriteLine(string.Join(" ", storage));

class Window(Memory<int> items)
{
    private readonly Memory<int> _items = items;

    public void Fill(int value) => _items.Span.Fill(value);
}
