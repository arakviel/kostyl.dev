// CS0023: без static-оператора ++ не можна взяти значення постфіксної форми
Counter a = new Counter();
a++;
Counter b = a++;

class Counter
{
    public int Value { get; private set; }

    public void operator ++() => Value++;
}
