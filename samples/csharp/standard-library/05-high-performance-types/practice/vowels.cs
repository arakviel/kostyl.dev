// Рівень 1. Голосні в частині рядка без виділення пам'яті
string text = "Програмування мовою C#";

long start = GC.GetAllocatedBytesForCurrentThread();
int total = CountVowels(text);
int firstWord = CountVowels(text.AsSpan(0, text.IndexOf(' ')));
long bytes = GC.GetAllocatedBytesForCurrentThread() - start;

Console.WriteLine($"усього: {total}");
Console.WriteLine($"у першому слові: {firstWord}");
Console.WriteLine($"виділено: {bytes}");

static int CountVowels(ReadOnlySpan<char> text)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if ("аеєиіїоуюяАЕЄИІЇОУЮЯ".Contains(symbol))
        {
            count++;
        }
    }

    return count;
}
