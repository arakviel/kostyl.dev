// Коли First та Single кидають виняток
int[] numbers = [10, 25, 40, 55];

Try("First", () => numbers.First(n => n > 100));
Try("Single", () => numbers.Single(n => n > 20));
Try("SingleOrDefault", () => numbers.SingleOrDefault(n => n > 20));
Try("ElementAt", () => numbers.ElementAt(10));

static void Try(string title, Func<int> action)
{
    try
    {
        Console.WriteLine(action());
    }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
    {
        Console.WriteLine($"{title}: {ex.GetType().Name}");
        Console.WriteLine($"  {ex.Message.Split('.')[0]}");
    }
}
