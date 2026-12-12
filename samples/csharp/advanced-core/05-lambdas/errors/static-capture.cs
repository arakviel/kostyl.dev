// static-лямбда не бачить локальних змінних і this
int factor = 3;
Func<int, int> scaled = static x => x * factor;

class Gate
{
    private int _limit = 3;

    public Func<int, bool> Make() => static x => x < _limit;
}
