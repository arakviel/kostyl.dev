// Об'єкт у метод передається за посиланням-копією: вміст міняти можна, змінну викликача — ні
Counter counter = new Counter();
counter.value = 10;

Increment(counter);
Console.WriteLine($"після Increment: {counter.value}");

Replace(counter);
Console.WriteLine($"після Replace:   {counter.value}  (змінна викликача не змінилась)");

Counter other = new Counter();
other.value = 99;
Swap(counter, other);
Console.WriteLine($"після Swap:      counter = {counter.value}, other = {other.value}");

static void Increment(Counter c)
{
    c.value++;                      // змінюємо той самий об'єкт
}

static void Replace(Counter c)
{
    c = new Counter();              // змінюємо лише локальну копію посилання
    c.value = -1;
}

static void Swap(Counter x, Counter y)
{
    Counter tmp = x;
    x = y;
    y = tmp;                        // міняємо лише локальні посилання
}

class Counter
{
    public int value;
}
