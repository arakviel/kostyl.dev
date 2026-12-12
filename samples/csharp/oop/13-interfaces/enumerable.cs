// foreach працює з усім, що реалізує IEnumerable<T>
int[] array = [1, 2, 3];
List<int> list = [10, 20];
HashSet<int> set = [5, 5, 5];

Console.WriteLine($"масив:   {Total(array)}");
Console.WriteLine($"список:  {Total(list)}");
Console.WriteLine($"множина: {Total(set)}");
Console.WriteLine($"рядок:   {CountLetters("кіт і пес")}");

int Total(IEnumerable<int> numbers)
{
    int sum = 0;

    foreach (int number in numbers)
    {
        sum += number;
    }

    return sum;
}

int CountLetters(IEnumerable<char> symbols)
{
    int count = 0;

    foreach (char symbol in symbols)
    {
        if (char.IsLetter(symbol))
        {
            count++;
        }
    }

    return count;
}
