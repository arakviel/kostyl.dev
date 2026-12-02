// Чи виконується finally, якщо виняток ніхто не ловить
try
{
    Console.WriteLine("try");
    throw new InvalidOperationException("ніхто не ловить");
}
finally
{
    Console.WriteLine("finally");
}
