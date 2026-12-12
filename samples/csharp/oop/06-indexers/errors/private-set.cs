// CS0272: set індексатора закритий
Hall hall = new Hall();
hall[2] = true;

class Hall
{
    private readonly bool[] _taken = new bool[5];

    public bool this[int seat]
    {
        get => _taken[seat];
        private set => _taken[seat] = value;
    }
}
