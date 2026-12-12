// CS9258: у accessor-і слово field означає приховане поле, а не поле класу з таким іменем
Sample sample = new Sample();
Console.WriteLine(sample.Value);

class Sample
{
    private int field = 10;

    public int Value
    {
        get { return field; }
    }

    public int Read() => field;
}
