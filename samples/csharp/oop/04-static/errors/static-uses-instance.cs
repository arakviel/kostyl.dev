// CS0120: static-метод не має this і не бачить полів екземпляра
Counter.Report();

class Counter
{
    private int _own = 5;

    public static void Report()
    {
        Console.WriteLine(_own);
    }
}
