// Boxing int? дає або запакований int, або звичайний null
int? five = 5;
int? none = null;

object? first = five;
object? second = none;

Console.WriteLine($"тип у купі: {first?.GetType()}");
Console.WriteLine($"first is int: {first is int}");
Console.WriteLine($"second is null: {second is null}");
Console.WriteLine($"five.GetType(): {five.GetType()}");
Console.WriteLine($"typeof(int?): {typeof(int?)}");

try
{
    Console.WriteLine(none.GetType());
}
catch (NullReferenceException)
{
    Console.WriteLine("none.GetType(): NullReferenceException");
}
