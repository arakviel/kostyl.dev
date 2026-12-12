// Двоє користувачів з однаковим номером — один і той самий користувач
HashSet<User> users = new HashSet<User>(new ById())
{
    new User(1, "olena"),
    new User(2, "pavlo"),
    new User(1, "olena.k")
};

Console.WriteLine(users.Count);

foreach (User user in users)
{
    Console.WriteLine(user.Login);
}

record User(int Id, string Login);

class ById : IEqualityComparer<User>
{
    public bool Equals(User? left, User? right) => left?.Id == right?.Id;

    public int GetHashCode(User user) => user.Id.GetHashCode();
}
