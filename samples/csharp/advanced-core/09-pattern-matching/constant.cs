// Константний шаблон: числа, символи, рядки, переліки, const, null
const int Limit = 100;

int amount = 100;
char key = 'q';
string command = "save";
Day day = Day.Saturday;
string? name = null;

Console.WriteLine(amount is Limit);
Console.WriteLine(key is 'q' or 'Q');
Console.WriteLine(command is "save");
Console.WriteLine(day is Day.Saturday or Day.Sunday);
Console.WriteLine(name is null);

double zero = 0;
double nan = zero / zero;

Console.WriteLine($"is: {nan is double.NaN}, ==: {nan == double.NaN}");

object small = 5;
object big = 5L;

Console.WriteLine($"{small is 5} {big is 5} {big is 5L}");

enum Day { Monday, Saturday, Sunday }
