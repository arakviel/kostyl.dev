// Двобій: урон і захист залежать від класу персонажа, перебіг бою спільний
Fight(new Knight("Лицар"), new Mage("Маг"));
Fight(new Archer("Лучниця"), new Knight("Лицар"));

void Fight(Character first, Character second)
{
    Console.WriteLine($"{first.Name} проти: {second.Name}");
    int round = 0;

    while (first.IsAlive && second.IsAlive)
    {
        round++;
        second.Take(first.Attack(round));

        if (second.IsAlive)
        {
            first.Take(second.Attack(round));
        }

        Console.WriteLine($"  раунд {round}: {first.Health} і {second.Health}");
    }

    Character winner = first.IsAlive ? first : second;
    Console.WriteLine($"  переможець: {winner.Name}");
}

abstract class Character
{
    public string Name { get; }

    public int Health { get; private set; } = 60;

    public bool IsAlive => Health > 0;

    protected Character(string name) => Name = name;

    public abstract int Attack(int round);

    public void Take(int damage) => Health = Math.Max(0, Health - Reduce(damage));

    protected virtual int Reduce(int damage) => damage;
}

class Knight : Character
{
    public Knight(string name) : base(name) { }

    public override int Attack(int round) => 16;

    protected override int Reduce(int damage) => Math.Max(0, damage - 5);
}

class Archer : Character
{
    public Archer(string name) : base(name) { }

    public override int Attack(int round) => round % 3 == 0 ? 30 : 14;
}

class Mage : Character
{
    public Mage(string name) : base(name) { }

    public override int Attack(int round) => round % 2 == 0 ? 32 : 8;
}
