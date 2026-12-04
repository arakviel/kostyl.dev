Console.WriteLine("Main");
Box first = new Box();
Box second = new Box();
Console.WriteLine($"Box.count = {Box.count}");

class Box
{
    public static int count = Mark("static count", 10);
    private int _id = Mark("instance _id", 1);

    static Box()
    {
        Console.WriteLine("static ctor");
        count++;
    }

    public Box()
    {
        Console.WriteLine($"ctor, _id = {_id}, count = {count}");
        count++;
    }

    private static int Mark(string name, int value)
    {
        Console.WriteLine($"{name} = {value}");
        return value;
    }
}
