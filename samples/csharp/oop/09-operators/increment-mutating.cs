// Помилка проєктування: оператор ++ змінює свій операнд
Level a = new Level(1);
Level b = a++;

Console.WriteLine($"a = {a.Value}, b = {b.Value}");

class Level
{
    public int Value { get; private set; }

    public Level(int value) => Value = value;

    public static Level operator ++(Level level)
    {
        level.Value++;
        return level;
    }
}
