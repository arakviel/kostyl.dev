// Елементи читають усі, записують лише методи класу
Hall hall = new Hall(5);
Console.WriteLine($"бронювання місця 2: {hall.Book(2)}");
Console.WriteLine($"бронювання місця 2: {hall.Book(2)}");
Console.WriteLine($"місце 2 зайняте: {hall[2]}, місце 3 зайняте: {hall[3]}");

class Hall
{
    private readonly bool[] _taken;

    public Hall(int seats)
    {
        _taken = new bool[seats];
    }

    public bool this[int seat]
    {
        get => _taken[seat];
        private set => _taken[seat] = value;
    }

    public bool Book(int seat)
    {
        if (this[seat])
        {
            return false;
        }
        this[seat] = true;
        return true;
    }
}
