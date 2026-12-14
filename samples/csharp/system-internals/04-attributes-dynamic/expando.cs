// ExpandoObject: члени додають під час виконання
#:property PublishAot=false
using System.Dynamic;

dynamic settings = new ExpandoObject();
settings.Title = "Журнал";
settings.Retries = 3;
settings.Print = (Action)(() => Console.WriteLine($"{settings.Title}: спроб {settings.Retries}"));

settings.Print();

var members = (IDictionary<string, object?>)settings;
Console.WriteLine(string.Join(", ", members.Keys));

members["Theme"] = "темна";
Console.WriteLine(settings.Theme);

members.Remove("Retries");
Console.WriteLine(members.ContainsKey("Retries"));
