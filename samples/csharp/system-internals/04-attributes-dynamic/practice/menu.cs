// Рівень 1. Меню з методів, позначених атрибутом
#:property PublishAot=false
using System.Reflection;

var items = typeof(Actions).GetMethods()
    .Select(m => (Method: m, Item: m.GetCustomAttribute<MenuItemAttribute>()))
    .Where(x => x.Item is not null)
    .OrderBy(x => x.Item!.Order);

foreach (var (method, item) in items)
{
    Console.WriteLine($"{item!.Order}. {item.Title}: {method.Invoke(null, null)}");
}

[AttributeUsage(AttributeTargets.Method)]
class MenuItemAttribute(int order, string title) : Attribute
{
    public int Order => order;

    public string Title => title;
}

static class Actions
{
    [MenuItem(2, "Зберегти")]
    public static string Save() => "збережено";

    [MenuItem(1, "Відкрити")]
    public static string Open() => "відкрито";

    public static string Hidden() => "не в меню";
}
