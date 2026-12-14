// Без Dispose дані лишаються в буфері й не потрапляють у файл
using System.Runtime.CompilerServices;

string folder = Directory.CreateTempSubdirectory().FullName;
string lost = Path.Combine(folder, "lost.txt");
string saved = Path.Combine(folder, "saved.txt");

Write(lost, close: false);
Write(saved, close: true);

GC.Collect();
GC.WaitForPendingFinalizers();

Console.WriteLine($"без Dispose: {new FileInfo(lost).Length} байтів");
Console.WriteLine($"з Dispose:   {new FileInfo(saved).Length} байтів");

[MethodImpl(MethodImplOptions.NoInlining)]
static void Write(string path, bool close)
{
    StreamWriter writer = new(path);
    writer.Write("звіт готовий");

    if (close)
    {
        writer.Dispose();
    }
}
