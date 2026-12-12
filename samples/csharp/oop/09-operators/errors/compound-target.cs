// CS0200 і CS0191: складений оператор потребує змінюваної цілі
Holder holder = new Holder();
holder.Total += 5;

class Sum
{
    public int Value { get; private set; }

    public void operator +=(int step) => Value += step;
}

class Holder
{
    private readonly Sum _inner = new Sum();

    public Sum Total => _inner;

    public void Bump() => _inner += 100;
}
