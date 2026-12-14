// Без AllowMultiple атрибут застосовують один раз
Console.WriteLine(new User());

class TagAttribute(string name) : Attribute
{
    public string Name => name;
}

[Tag("перший")]
[Tag("другий")]
class User;
