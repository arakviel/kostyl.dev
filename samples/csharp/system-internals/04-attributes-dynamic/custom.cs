// Власний атрибут і його читання
#:property PublishAot=false
using System.Reflection;

foreach (Type type in Assembly.GetExecutingAssembly().GetTypes().OrderBy(t => t.Name))
{
    AuthorAttribute? author = type.GetCustomAttribute<AuthorAttribute>();

    if (author is not null)
    {
        Console.WriteLine($"{type.Name}: {author.Name}, версія {author.Version}");
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
class AuthorAttribute(string name) : Attribute
{
    public string Name { get; } = name;

    public int Version { get; set; } = 1;
}

[Author("Олена")]
class Parser;

[Author("Марко", Version = 3)]
class Printer;

class Helper;
