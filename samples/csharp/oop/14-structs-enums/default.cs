// new() викликає конструктор без параметрів, default і масив — ні
Volume created = new Volume();
Volume empty = default;
Volume[] array = new Volume[2];

Console.WriteLine($"new Volume(): {created.Level}");
Console.WriteLine($"default: {empty.Level}");
Console.WriteLine($"елемент масиву: {array[0].Level}");

struct Volume
{
    public int Level { get; set; } = 50;

    public Volume() { }
}
