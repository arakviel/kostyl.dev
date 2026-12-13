// Скільки разів читається властивість і викликається Deconstruct
Sensor sensor = new Sensor();

Console.WriteLine(sensor switch
{
    { Value: > 100 } => "перегрів",
    { Value: > 10 } => "норма",
    { Value: > 0 } => "холодно",
    _ => "вимкнено"
});

Pair pair = new Pair();

Console.WriteLine(pair switch
{
    (1, 1) => "a",
    (1, 2) => "b",
    (2, _) => "c",
    _ => "d"
});

class Sensor
{
    public int Value
    {
        get
        {
            Console.WriteLine("  читання Value");
            return 50;
        }
    }
}

class Pair
{
    public void Deconstruct(out int first, out int second)
    {
        Console.WriteLine("  виклик Deconstruct");
        (first, second) = (1, 2);
    }
}
