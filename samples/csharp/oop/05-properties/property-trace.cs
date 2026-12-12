// Повідомлення в accessor-ах показують, коли вони викликаються
Counter counter = new Counter();

Console.WriteLine("counter.Value = 5;");
counter.Value = 5;

Console.WriteLine("int copy = counter.Value;");
int copy = counter.Value;

Console.WriteLine("counter.Value += 10;");
counter.Value += 10;

Console.WriteLine("counter.Value++;");
counter.Value++;

Console.WriteLine($"copy = {copy}");

class Counter
{
    private int _value;

    public int Value
    {
        get
        {
            Console.WriteLine($"  get повертає {_value}");
            return _value;
        }
        set
        {
            Console.WriteLine($"  set отримує {value}");
            _value = value;
        }
    }
}
