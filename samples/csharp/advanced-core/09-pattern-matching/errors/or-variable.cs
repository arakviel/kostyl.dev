// У гілці or не можна оголосити змінну
object value = 1;

if (value is int number or string text)
{
    Console.WriteLine();
}
