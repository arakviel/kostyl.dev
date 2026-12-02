(string Name, int Age) person = ("Олена", 19);

Console.WriteLine(person.GetType());
var fields = person.GetType().GetFields();
Console.WriteLine($"поля: {fields[0].Name}, {fields[1].Name}");
Console.WriteLine($"це структура: {person.GetType().IsValueType}");

// копія кортежу незалежна від оригіналу
var copy = person;
copy.Age = 20;
Console.WriteLine($"person.Age = {person.Age}, copy.Age = {copy.Age}");
