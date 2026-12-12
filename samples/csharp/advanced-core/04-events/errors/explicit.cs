// Явна реалізація події інтерфейсу вимагає add і remove
Counter counter = new Counter();

interface ICounter
{
    event EventHandler? Changed;
}

class Counter : ICounter
{
    event EventHandler? ICounter.Changed;
}
