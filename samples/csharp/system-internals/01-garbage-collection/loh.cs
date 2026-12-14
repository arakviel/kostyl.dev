// Купа великих об'єктів: поріг і порожнечі
using System.Runtime;

Console.WriteLine($"byte[84_000]: покоління {GC.GetGeneration(new byte[84_000])}");
Console.WriteLine($"byte[85_000]: покоління {GC.GetGeneration(new byte[85_000])}");

List<byte[]?> blocks = new();

for (int i = 0; i < 200; i++)
{
    blocks.Add(new byte[100_000]);
}

for (int i = 0; i < blocks.Count; i += 2)
{
    blocks[i] = null;
}

GC.Collect();
Print("звільнили половину");

GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
GC.Collect();
Print("після ущільнення");

GC.KeepAlive(blocks);

static void Print(string title)
{
    var loh = GC.GetGCMemoryInfo().GenerationInfo[3];
    double size = loh.SizeAfterBytes / 1_000_000.0;
    double holes = loh.FragmentationAfterBytes / 1_000_000.0;
    Console.WriteLine($"{title,-19} LOH {size:F1} МБ, з них порожніх {holes:F1} МБ");
}
