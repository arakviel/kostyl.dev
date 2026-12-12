// ++ і -- через ?. не дозволені
Counter? counter = new Counter();
counter?.Value++;

class Counter
{
    public int Value { get; set; }
}
