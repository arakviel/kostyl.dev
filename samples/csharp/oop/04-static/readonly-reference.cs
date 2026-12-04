// readonly захищає змінну, а не об'єкт, на який вона вказує
Team team = new Team();
team.Add("Олена");
team.Add("Тарас");
Console.WriteLine($"до Reset: {team.Count()}");

team.Reset();
Console.WriteLine($"після Reset: {team.Count()}");

class Team
{
    private readonly List<string> _members = [];

    public void Add(string name)
    {
        _members.Add(name);
    }

    public void Reset()
    {
        _members.Clear();      // змінюємо вміст списку, але не саму змінну
    }

    public int Count() => _members.Count;
}
