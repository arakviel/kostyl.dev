// Ті самі дані, прочитані як байти: лише для unmanaged-типів
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

int[] numbers = [1, 258];
ReadOnlySpan<byte> raw = Bytes<int>(numbers);

Console.WriteLine($"{raw.Length} байтів: {Convert.ToHexString(raw)}");

Point[] points = [new(1, 2)];
Console.WriteLine($"Point: {Unsafe.SizeOf<Point>()} байтів: {Convert.ToHexString(Bytes<Point>(points))}");

byte[] data = [5, 0, 0, 0, 1, 1, 0, 0];
ReadOnlySpan<int> back = MemoryMarshal.Cast<byte, int>(data);
Console.WriteLine($"назад: {back[0]} {back[1]}");

static ReadOnlySpan<byte> Bytes<T>(ReadOnlySpan<T> values) where T : unmanaged =>
    MemoryMarshal.AsBytes(values);

record struct Point(int X, int Y);
