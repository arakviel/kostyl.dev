Console.WriteLine(new Point3());

struct Point
{
    protected int x;

    public virtual void Reset() => x = 0;
}

struct Point3 : Point
{
}
