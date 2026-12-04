// До static-поля звертаються через ім'я типу, до поля екземпляра — через змінну
Counter a = new Counter();
Counter b = new Counter();

a.own = 5;
b.own = 7;
Counter.total = 100;
Counter.total += a.own + b.own;

Console.WriteLine($"a.own = {a.own}, b.own = {b.own}");
Console.WriteLine($"Counter.total = {Counter.total}");

class Counter
{
    public int own;
    public static int total;
}
