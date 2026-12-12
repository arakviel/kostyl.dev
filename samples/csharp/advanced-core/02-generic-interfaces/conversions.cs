// Три способи перетворити число в тип T
using System.Numerics;

Show<byte>(42);
Show<byte>(300);
Show<byte>(-5);

Console.WriteLine(int.CreateChecked(3.9));

static void Show<T>(int source) where T : INumber<T>
{
    string exact;

    try
    {
        exact = $"{T.CreateChecked(source)}";
    }
    catch (OverflowException)
    {
        exact = "виняток";
    }

    Console.WriteLine($"{source,3}: checked {exact}, saturating {T.CreateSaturating(source)}, truncating {T.CreateTruncating(source)}");
}
