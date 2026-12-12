// Скільки пам'яті займає значення разом із прапорцем «чи є значення»
using System.Runtime.CompilerServices;

Console.WriteLine($"byte?    {Unsafe.SizeOf<byte?>(),2} Б (byte {sizeof(byte)} Б)");
Console.WriteLine($"int?     {Unsafe.SizeOf<int?>(),2} Б (int {sizeof(int)} Б)");
Console.WriteLine($"long?    {Unsafe.SizeOf<long?>(),2} Б (long {sizeof(long)} Б)");
Console.WriteLine($"decimal? {Unsafe.SizeOf<decimal?>(),2} Б (decimal {sizeof(decimal)} Б)");

long start = GC.GetAllocatedBytesForCurrentThread();
int[] plain = new int[1000];
long plainBytes = GC.GetAllocatedBytesForCurrentThread() - start;

start = GC.GetAllocatedBytesForCurrentThread();
int?[] optional = new int?[1000];
long optionalBytes = GC.GetAllocatedBytesForCurrentThread() - start;

Console.WriteLine($"int[{plain.Length}]  : {plainBytes} Б");
Console.WriteLine($"int?[{optional.Length}] : {optionalBytes} Б");
