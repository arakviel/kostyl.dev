// Масив після Return вже не ваш
using System.Buffers;

ArrayPool<char> pool = ArrayPool<char>.Shared;

char[] first = pool.Rent(16);
"пароль".CopyTo(first);
pool.Return(first);

char[] second = pool.Rent(16);

Console.WriteLine($"той самий масив: {ReferenceEquals(first, second)}");
Console.WriteLine($"новий власник бачить: {second.AsSpan(0, 6)}");

"товар".CopyTo(second);
Console.WriteLine($"старе посилання бачить: {first.AsSpan(0, 5)}");

pool.Return(second, clearArray: true);
char[] third = pool.Rent(16);
Console.WriteLine($"після clearArray перший символ порожній: {third[0] == '\0'}");
