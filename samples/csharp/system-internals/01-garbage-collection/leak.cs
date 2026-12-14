// Витік: статичний словник лише росте, тому GC нічого не може звільнити
for (int request = 1; request <= 5_000; request++)
{
    Sessions.Items[request] = new byte[10_000];

    if (request % 1_000 == 0)
    {
        long memory = GC.GetTotalMemory(forceFullCollection: true) / 1_000_000;
        Console.WriteLine($"запитів {request}: у словнику {Sessions.Items.Count}, зайнято {memory} МБ");
    }
}

static class Sessions
{
    public static readonly Dictionary<int, byte[]> Items = new();
}
