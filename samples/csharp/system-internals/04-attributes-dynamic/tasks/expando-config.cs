// Налаштування з рядків «ключ=значення»
#:property PublishAot=false
using System.Dynamic;

string[] lines = ["host=localhost", "port=8080", "debug=true"];

var members = (IDictionary<string, object?>)new ExpandoObject();

foreach (string line in lines)
{
    string[] parts = line.Split('=');

    members[parts[0]] = parts[1] switch
    {
        var text when int.TryParse(text, out int number) => number,
        var text when bool.TryParse(text, out bool flag) => flag,
        var text => text
    };
}

dynamic config = members;

Console.WriteLine($"{config.host}:{config.port + 1}, debug: {config.debug}");

foreach ((string key, object? value) in members)
{
    Console.WriteLine($"{key} ({value!.GetType().Name})");
}
