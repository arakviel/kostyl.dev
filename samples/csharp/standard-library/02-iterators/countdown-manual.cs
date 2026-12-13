// Власна послідовність без yield: усе, що вимагають інтерфейси
using System.Collections;

Countdown countdown = new(3);

foreach (int number in countdown)
{
    Console.Write($"{number} ");
}

Console.WriteLine();

foreach (int number in countdown)
{
    Console.Write($"{number} ");
}

Console.WriteLine();

class Countdown : IEnumerable<int>
{
    private readonly int _start;

    public Countdown(int start) => _start = start;

    public IEnumerator<int> GetEnumerator() => new Enumerator(_start);

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private sealed class Enumerator : IEnumerator<int>
    {
        private int _next;

        public Enumerator(int start) => _next = start;

        public int Current { get; private set; }

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (_next == 0)
            {
                return false;
            }

            Current = _next--;
            return true;
        }

        public void Reset() => throw new NotSupportedException();

        public void Dispose()
        {
        }
    }
}
