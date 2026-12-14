// Рівень 2. Копіювання властивостей з однаковими іменами й типами
#:property PublishAot=false
using System.Reflection;

UserDto dto = new() { Name = "Марко", Email = "marko@college.ua", Age = "19", Password = "secret" };
User user = Map<User>(dto);

Console.WriteLine($"{user.Name}, {user.Email}, {user.Age}");

static T Map<T>(object source) where T : new()
{
    T target = new();

    foreach (PropertyInfo to in typeof(T).GetProperties())
    {
        PropertyInfo? from = source.GetType().GetProperty(to.Name);

        if (from is not null && to.CanWrite && from.PropertyType == to.PropertyType)
        {
            to.SetValue(target, from.GetValue(source));
        }
    }

    return target;
}

class UserDto
{
    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Age { get; set; } = "";

    public string Password { get; set; } = "";
}

class User
{
    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public int Age { get; set; }
}
