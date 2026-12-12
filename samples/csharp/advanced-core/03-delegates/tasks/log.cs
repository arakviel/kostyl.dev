// Два отримувачі одного повідомлення: консоль і лічильник
Counter counter = new Counter();

Action<string>? log = Console.WriteLine;
log += counter.Count;

log("старт");
log("робота");

log -= Console.WriteLine;
log?.Invoke("тихе повідомлення");

Console.WriteLine($"отримано: {counter.Total}");

class Counter
{
    public int Total { get; private set; }

    public void Count(string message) => Total++;
}
