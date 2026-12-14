// Рівень 3. Пул з'єднань: Dispose повертає, а не знищує
ConnectionPool pool = new();

using (Lease a = pool.Rent())
using (Lease b = pool.Rent())
{
    Console.WriteLine($"видано: {a.Id} і {b.Id}");
}

using (Lease c = pool.Rent())
{
    Console.WriteLine($"видано: {c.Id}");
    c.Dispose();
}

Console.WriteLine($"створено з'єднань: {pool.Created}, вільних: {pool.Free}");

class ConnectionPool
{
    private readonly Stack<int> _free = new();

    public int Created { get; private set; }

    public int Free => _free.Count;

    public Lease Rent()
    {
        int id = _free.Count > 0 ? _free.Pop() : ++Created;
        return new Lease(this, id);
    }

    public void Return(int id) => _free.Push(id);
}

sealed class Lease(ConnectionPool pool, int id) : IDisposable
{
    private bool _returned;

    public int Id => id;

    public void Dispose()
    {
        if (!_returned)
        {
            _returned = true;
            pool.Return(id);
        }
    }
}
