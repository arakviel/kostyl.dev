// Span — це посилання на перший елемент і довжина
using System.Reflection;
using System.Runtime.CompilerServices;

foreach (FieldInfo field in typeof(Span<int>).GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
{
    Console.WriteLine($"{field.FieldType.Name} {field.Name}");
}

Console.WriteLine($"Span<int>:   {Unsafe.SizeOf<Span<int>>()} байтів");
Console.WriteLine($"Memory<int>: {Unsafe.SizeOf<Memory<int>>()} байтів");
Console.WriteLine(typeof(Span<int>).IsByRefLike);
