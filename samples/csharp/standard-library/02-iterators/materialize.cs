// Матеріалізація: результат обчислено один раз і збережено
int calls = 0;

IEnumerable<int> lazy = Squares(3);

Console.WriteLine($"{string.Join(" ", lazy)} | {string.Join(" ", lazy)}");
Console.WriteLine($"обчислень: {calls}");

calls = 0;
List<int> ready = [.. Squares(3)];

Console.WriteLine($"{string.Join(" ", ready)} | {string.Join(" ", ready)}");
Console.WriteLine($"обчислень: {calls}");

IEnumerable<int> Squares(int count)
{
    for (int i = 1; i <= count; i++)
    {
        calls++;
        yield return i * i;
    }
}
