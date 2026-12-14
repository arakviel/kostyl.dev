// Обмежений кеш: найстаріший запис видаляється
for (int request = 1; request <= 5_000; request++)
{
    Sessions.Add(request, new byte[10_000]);

    if (request % 1_000 == 0)
    {
        long memory = GC.GetTotalMemory(forceFullCollection: true) / 1_000_000;
        Console.WriteLine($"запитів {request}: у словнику {Sessions.Count}, зайнято {memory} МБ");
    }
}

static class Sessions
{
    private const int Limit = 100;
    private static readonly Dictionary<int, byte[]> Items = new();
    private static readonly Queue<int> Order = new();

    public static int Count => Items.Count;

    public static void Add(int id, byte[] data)
    {
        Items[id] = data;
        Order.Enqueue(id);

        if (Order.Count > Limit)
        {
            Items.Remove(Order.Dequeue());
        }
    }
}
