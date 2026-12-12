// Типові попередження аналізу null
string? first = Console.ReadLine();
string? second = Console.ReadLine();
string? third = Console.ReadLine();

Greet(null);
Greet(first);
string name = second;
Console.WriteLine(third.Length);
Console.WriteLine($"{name} {Echo(third)}");

void Greet(string who) => Console.WriteLine($"Привіт, {who}!");

string Echo(string? value)
{
    return value;
}
