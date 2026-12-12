// Обмеження базового класу похідний клас повторює
class Ranking<T> where T : IComparable<T>
{
}

class TopThree<T> : Ranking<T>
{
}

class Program
{
    static void Main()
    {
    }
}
