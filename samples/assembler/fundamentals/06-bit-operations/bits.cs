// Ті самі побітові операції мовою C#: dotnet run bits.cs
using System.Numerics;

int x = -7;
Console.WriteLine($"x >> 1  = {x >> 1}");       // арифметичний зсув, як sar
Console.WriteLine($"x >>> 1 = {x >>> 1}");      // логічний зсув, як shr
Console.WriteLine($"x / 2   = {x / 2}");        // ділення округлює до нуля

var rights = FileRights.Read;
rights |= FileRights.Write;                     // встановити
rights &= ~FileRights.Read;                     // скинути
rights ^= FileRights.Hidden;                    // перемкнути
Console.WriteLine(rights);

Console.WriteLine(BitOperations.PopCount(12u ^ 10u));
Console.WriteLine(BitOperations.RotateLeft(0x80000001u, 1));

int max = int.MaxValue;
Console.WriteLine(unchecked(max + 1));
try
{
    Console.WriteLine(checked(max + 1));
}
catch (OverflowException)
{
    Console.WriteLine("OverflowException");
}

[Flags]
enum FileRights { Read = 1, Write = 2, Execute = 4, Hidden = 8 }
