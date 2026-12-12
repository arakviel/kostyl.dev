// CS0106, CS9310, CS9308: складений оператор — public, не static і void
class Counter
{
    public static void operator +=(int step) { }

    public int operator -=(int step) => step;

    private void operator *=(int factor) { }
}
