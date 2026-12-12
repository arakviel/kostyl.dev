// Повідомлення в accessor-ах показують, які дужки що викликають
Scores scores = new Scores();

Console.WriteLine("scores[2] = 10;");
scores[2] = 10;

Console.WriteLine("int copy = scores[2];");
int copy = scores[2];

Console.WriteLine("scores[2] += 5;");
scores[2] += 5;

Console.WriteLine($"copy = {copy}");

class Scores
{
    private int[] _values = new int[5];

    public int this[int index]
    {
        get
        {
            Console.WriteLine($"  get[{index}] повертає {_values[index]}");
            return _values[index];
        }
        set
        {
            Console.WriteLine($"  set[{index}] отримує {value}");
            _values[index] = value;
        }
    }
}
