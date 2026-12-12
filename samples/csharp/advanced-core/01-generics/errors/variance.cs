// out дозволяє T лише на виході, in — лише на вході
interface ISource<out T>
{
    void Add(T item);
}

interface ISink<in T>
{
    T Get();
}

class Program
{
    static void Main()
    {
    }
}
