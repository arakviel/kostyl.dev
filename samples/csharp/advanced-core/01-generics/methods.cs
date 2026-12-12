// Узагальнений метод: параметр типу належить методу, а не класу
int small = 1;
int big = 2;
Tools.Swap<int>(ref small, ref big);
Console.WriteLine($"{small} {big}");

string left = "ліво";
string right = "право";
Tools.Swap(ref left, ref right); // тип виведено з аргументів
Console.WriteLine($"{left} {right}");

int[] zeros = Tools.Repeat(0, 3);
string[] echo = Tools.Repeat("ау", 2);
Console.WriteLine(string.Join(", ", zeros));
Console.WriteLine(string.Join(", ", echo));

static class Tools
{
    public static void Swap<T>(ref T first, ref T second)
    {
        T temporary = first;
        first = second;
        second = temporary;
    }

    public static T[] Repeat<T>(T value, int count)
    {
        T[] items = new T[count];

        for (int i = 0; i < count; i++)
        {
            items[i] = value;
        }

        return items;
    }
}
