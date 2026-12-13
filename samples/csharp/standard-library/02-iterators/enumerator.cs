// foreach вручну: GetEnumerator, MoveNext, Current, Dispose
List<string> cities = ["Київ", "Львів"];

IEnumerator<string> cursor = cities.GetEnumerator();

try
{
    while (cursor.MoveNext())
    {
        Console.WriteLine(cursor.Current);
    }

    Console.WriteLine($"ще раз: {cursor.MoveNext()}");
}
finally
{
    cursor.Dispose();
}

IEnumerator<string> second = cities.GetEnumerator();
second.MoveNext();
Console.WriteLine($"новий перебір знову з початку: {second.Current}");
