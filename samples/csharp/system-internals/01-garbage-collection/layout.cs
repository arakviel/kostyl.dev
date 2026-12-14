// Runtime переставляє поля класу, щоб зменшити вирівнювання
using System.Runtime.InteropServices;

long start = GC.GetAllocatedBytesForCurrentThread();
var auto = new AutoLayout { A = 1, B = 2, C = 3 };
long first = GC.GetAllocatedBytesForCurrentThread() - start;

start = GC.GetAllocatedBytesForCurrentThread();
var sequential = new SequentialLayout { A = 1, B = 2, C = 3 };
long second = GC.GetAllocatedBytesForCurrentThread() - start;

Console.WriteLine($"порядок обирає runtime: {first} байтів");
Console.WriteLine($"порядок оголошення:     {second} байтів");
GC.KeepAlive(auto);
GC.KeepAlive(sequential);

class AutoLayout
{
    public byte A;
    public long B;
    public byte C;
}

[StructLayout(LayoutKind.Sequential)]
class SequentialLayout
{
    public byte A;
    public long B;
    public byte C;
}
