// Передбачте порядок рядків
IEnumerable<string> names = Names();
Console.WriteLine("A");

foreach (string name in names)
{
    Console.WriteLine(name);
}

Console.WriteLine("B");

foreach (string name in names)
{
    Console.WriteLine(name);
    break;
}

static IEnumerable<string> Names()
{
    Console.WriteLine("старт");
    yield return "x";
    Console.WriteLine("далі");
    yield return "y";
    Console.WriteLine("кінець");
}
