// abstract override змушує нащадків написати власний ToString
Entity[] items = [new User("olena"), new Course("C#")];

foreach (Entity item in items)
{
    Console.WriteLine(item);
}

abstract class Entity
{
    public abstract override string ToString();
}

class User : Entity
{
    private readonly string _login;

    public User(string login) => _login = login;

    public override string ToString() => $"користувач {_login}";
}

class Course : Entity
{
    private readonly string _title;

    public Course(string title) => _title = title;

    public override string ToString() => $"курс {_title}";
}
