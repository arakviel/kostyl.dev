User user = new User("Марія");

user.Grant(Permissions.Read | Permissions.Comment);
user.Print();

user.Grant(Permissions.Edit);
user.Revoke(Permissions.Comment);
user.Print();

Console.WriteLine($"може видаляти: {user.Can(Permissions.Delete)}");

string[] requests = ["Read, Delete", "Publish", "64"];

foreach (string request in requests)
{
    if (Enum.TryParse(request, out Permissions asked) && (asked & ~Permissions.All) == 0)
    {
        Console.WriteLine($"{request}: {(user.Can(asked) ? "дозволено" : "відмовлено")}");
    }
    else
    {
        Console.WriteLine($"{request}: невідомі права");
    }
}

[Flags]
enum Permissions
{
    None = 0,
    Read = 1 << 0,
    Comment = 1 << 1,
    Edit = 1 << 2,
    Delete = 1 << 3,
    All = Read | Comment | Edit | Delete
}

class User
{
    private readonly string _name;
    private Permissions _permissions;

    public User(string name) => _name = name;

    public void Grant(Permissions value) => _permissions |= value;

    public void Revoke(Permissions value) => _permissions &= ~value;

    public bool Can(Permissions value) => _permissions.HasFlag(value);

    public void Print() => Console.WriteLine($"{_name}: {_permissions}");
}
