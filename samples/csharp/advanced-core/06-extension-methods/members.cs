// C# 14: extension-блок додає і методи, і властивості
string title = "методи розширення";

Console.WriteLine(title.WordCount);
Console.WriteLine(title.Shorten(6));
Console.WriteLine(TextExtensions.Shorten(title, 3));

List<int> numbers = [3, 8, 5];
Console.WriteLine($"{numbers.IsEmpty} {numbers.LastItem}");

numbers.LastItem = 10;
Console.WriteLine(string.Join(" ", numbers));

static class TextExtensions
{
    extension(string text)
    {
        public int WordCount => text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

        public string Shorten(int length) =>
            text.Length <= length ? text : text.Substring(0, length) + "…";
    }
}

static class ListExtensions
{
    extension<T>(List<T> list)
    {
        public bool IsEmpty => list.Count == 0;

        public T LastItem
        {
            get => list[list.Count - 1];
            set => list[list.Count - 1] = value;
        }
    }
}
