// T1 і T2 можуть збігтися, тому таку пару реалізувати не можна
interface IPrinter<T>
{
    void Print(T value);
}

class Both<T1, T2> : IPrinter<T1>, IPrinter<T2>
{
    public void Print(T1 value)
    {
    }

    public void Print(T2 value)
    {
    }
}

class Program
{
    static void Main()
    {
    }
}
