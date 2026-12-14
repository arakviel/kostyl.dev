// Ліміт купи задають змінною DOTNET_GCHeapHardLimit (значення шістнадцяткове)
List<byte[]> blocks = new();

try
{
    while (blocks.Count < 200)
    {
        blocks.Add(new byte[1_000_000]);
    }

    Console.WriteLine($"виділено блоків: {blocks.Count}");
}
catch (OutOfMemoryException)
{
    int count = blocks.Count;
    blocks.Clear();
    Console.WriteLine($"OutOfMemoryException після {count} блоків по 1 МБ");
}
