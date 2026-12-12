// Що захопити не можна
int limit;
Func<int, bool> small = x => x < limit;

static class Calc
{
    public static void Run(out int result)
    {
        result = 0;
        Action bump = () => result++;
    }
}

struct Point
{
    private int _x;

    public Point(int x) => _x = x;

    public Func<int> Reader() => () => _x;
}
