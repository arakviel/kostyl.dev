// У якому порядку викликаються Dispose
try
{
    using Step first = new("A");

    using (Step second = new("B"))
    {
        using Step third = new("C");
    }

    using Step fourth = new("D");
    throw new InvalidOperationException("збій");
}
catch (InvalidOperationException)
{
    Console.WriteLine("catch");
}

sealed class Step : IDisposable
{
    private readonly string _name;

    public Step(string name)
    {
        _name = name;
        Console.Write($"+{_name} ");
    }

    public void Dispose() => Console.Write($"-{_name} ");
}
