// Скільки копій машинного коду створює JIT (див. README)
Printer.Show(1);
Printer.Show(2.5);
Printer.Show('a');
Printer.Show("рядок");
Printer.Show(new List<int>());
Printer.Show(new object());

static class Printer
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static void Show<T>(T value) => Console.WriteLine(typeof(T).Name);
}
