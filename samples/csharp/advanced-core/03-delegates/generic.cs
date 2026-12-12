// Узагальнений делегат: один тип для багатьох сигнатур
string[] words = ["код", "делегат", "це"];
int[] lengths = Map<string, int>(words, Texts.Length);
string[] bars = Map<int, string>(lengths, Texts.Bar);

Console.WriteLine(string.Join(" ", lengths));
Console.WriteLine(string.Join(" ", bars));

static TResult[] Map<T, TResult>(T[] items, Transform<T, TResult> transform)
{
    TResult[] result = new TResult[items.Length];

    for (int i = 0; i < items.Length; i++)
    {
        result[i] = transform(items[i]);
    }

    return result;
}

delegate TResult Transform<T, TResult>(T item);

static class Texts
{
    public static int Length(string text) => text.Length;

    public static string Bar(int size) => new string('*', size);
}
