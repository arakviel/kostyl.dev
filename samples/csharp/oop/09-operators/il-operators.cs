// На які методи компілятор розкладає оператори
Money first = new Money(5m);
Money total = first + first;
total += first;
decimal amount = total;

Counter counter = new Counter();
counter += 2;
counter++;

Console.WriteLine($"{amount} {counter.Value}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static Money operator +(Money left, Money right) =>
        new Money(left.Amount + right.Amount);

    public static implicit operator decimal(Money money) => money.Amount;
}

class Counter
{
    public int Value { get; private set; }

    public void operator +=(int step) => Value += step;

    public void operator ++() => Value++;
}
