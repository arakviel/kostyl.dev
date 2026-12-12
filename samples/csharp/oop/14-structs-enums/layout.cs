// Порядок полів впливає на розмір структури через вирівнювання
using System.Runtime.CompilerServices;

Mixed mixed = new Mixed { first = 1, big = 2, last = 3 };
Compact compact = new Compact { big = 2, first = 1, last = 3 };

Console.WriteLine($"{mixed.GetType().Name}: {Unsafe.SizeOf<Mixed>()} Б");
Console.WriteLine($"{compact.GetType().Name}: {Unsafe.SizeOf<Compact>()} Б");

struct Mixed
{
    public byte first;
    public long big;
    public byte last;
}

struct Compact
{
    public long big;
    public byte first;
    public byte last;
}
