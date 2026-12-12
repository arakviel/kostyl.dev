// Розширення і реалізація за замовчуванням з однаковим іменем
Door door = new Door();
IOpenable openable = door;

door.Open();
openable.Open();

interface IOpenable
{
    void Open() => Console.WriteLine("реалізація за замовчуванням");
}

class Door : IOpenable;

static class OpenableExtensions
{
    public static void Open(this IOpenable item) => Console.WriteLine("метод розширення");
}
