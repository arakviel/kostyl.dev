// Один оператор ++ обслуговує префіксну й постфіксну форми
Level a = new Level(1);

Level b = a++;
Console.WriteLine($"b = a++: a = {a.Value}, b = {b.Value}");

Level c = ++a;
Console.WriteLine($"c = ++a: a = {a.Value}, c = {c.Value}");

Level d = a--;
Console.WriteLine($"d = a--: a = {a.Value}, d = {d.Value}");

class Level
{
    public int Value { get; }

    public Level(int value) => Value = value;

    public static Level operator ++(Level level) => new Level(level.Value + 1);

    public static Level operator --(Level level) => new Level(level.Value - 1);
}
