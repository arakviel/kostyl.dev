// Оператори для типу, код якого ви не змінюєте
Size card = new Size(90, 50);
Size margin = new Size(5, 5);

Console.WriteLine(card + margin);
Console.WriteLine(card * 2);
Console.WriteLine("=-" * 8);

List<int> marks = [10];
List<int> same = marks;
marks += 12;

Console.WriteLine(string.Join(" ", same));
Console.WriteLine($"той самий список: {ReferenceEquals(marks, same)}");

record struct Size(int Width, int Height);

static class Operators
{
    extension(Size)
    {
        public static Size operator +(Size left, Size right) =>
            new Size(left.Width + right.Width, left.Height + right.Height);

        public static Size operator *(Size size, int factor) =>
            new Size(size.Width * factor, size.Height * factor);
    }

    extension(string)
    {
        public static string operator *(string text, int times)
        {
            string result = "";

            for (int i = 0; i < times; i++)
            {
                result += text;
            }

            return result;
        }
    }

    extension<T>(List<T> list)
    {
        public void operator +=(T item) => list.Add(item);
    }
}
