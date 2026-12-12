// CS0206: властивість не можна передати як ref або out
Counter counter = new Counter();
Increase(ref counter.Value);

static void Increase(ref int number)
{
    number++;
}

class Counter
{
    public int Value { get; set; }
}
