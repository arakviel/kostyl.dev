// Найуживаніші члени класу GC
List<int[]> holder = new();
long before = GC.GetTotalMemory(forceFullCollection: true);

Fill(holder);
long after = GC.GetTotalMemory(forceFullCollection: true);
Console.WriteLine($"масив займає: {(after - before) / 1_000_000.0:F1} МБ");

holder.Clear();
long released = GC.GetTotalMemory(forceFullCollection: true);
Console.WriteLine($"звільнено:    {(after - released) / 1_000_000.0:F1} МБ");

long start = GC.GetAllocatedBytesForCurrentThread();
string text = new('a', 1000);
Console.WriteLine($"рядок з {text.Length} символів: {GC.GetAllocatedBytesForCurrentThread() - start} байтів");

if (GC.TryStartNoGCRegion(totalSize: 4_000_000))
{
    int collections = GC.CollectionCount(0);

    for (int i = 0; i < 10_000; i++)
    {
        byte[] temp = new byte[100];
        temp[0] = 1;
    }

    Console.WriteLine($"збирань у NoGCRegion: {GC.CollectionCount(0) - collections}");
    GC.EndNoGCRegion();
}

static void Fill(List<int[]> target)
{
    // виділення в окремому методі: після повернення на масив посилається лише список
    target.Add(new int[1_000_000]);
}
