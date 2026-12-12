Line<string> patients = new Line<string>();
patients.Join("Олена");
patients.Join("Павло");
Console.WriteLine($"заходить: {patients.Next()}");
Console.WriteLine($"чекають: {patients.Count}");

Line<int> tickets = new Line<int>();
tickets.Join(101);
tickets.Join(102);
Console.WriteLine($"талон: {tickets.Next()}");

class Line<T>
{
    private readonly List<T> _waiting = [];

    public int Count => _waiting.Count;

    public void Join(T item) => _waiting.Add(item);

    public T Next()
    {
        T item = _waiting[0];
        _waiting.RemoveAt(0);
        return item;
    }
}
