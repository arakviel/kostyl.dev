// Змінну, оголошену з using, не можна переприсвоїти
using Resource first = new();
first = new Resource();

class Resource : IDisposable
{
    public void Dispose()
    {
    }
}
