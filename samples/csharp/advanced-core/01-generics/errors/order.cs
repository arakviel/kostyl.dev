// Порядок обмежень фіксований
class First<T> where T : new(), IDisposable
{
}

class Second<T> where T : IDisposable, class
{
}
