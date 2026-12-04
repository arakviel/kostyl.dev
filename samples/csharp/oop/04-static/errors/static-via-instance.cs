// CS0176: до static-поля звертаються через ім'я типу, а не через об'єкт
Counter a = new Counter();
Console.WriteLine(a.total);

class Counter
{
    public static int total = 10;
}
