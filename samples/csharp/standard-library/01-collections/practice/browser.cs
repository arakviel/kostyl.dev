// Рівень 1. Історія браузера з переходами назад і вперед
Browser browser = new("головна");

browser.Open("новини");
browser.Open("спорт");
browser.Back();
browser.Back();
browser.Back();
browser.Forward();
browser.Open("погода");
browser.Forward();

class Browser
{
    private readonly Stack<string> _back = new();
    private readonly Stack<string> _forward = new();
    private string _current;

    public Browser(string start)
    {
        _current = start;
        Show("старт");
    }

    public void Open(string page)
    {
        _back.Push(_current);
        _forward.Clear();
        _current = page;
        Show("перехід");
    }

    public void Back() => Move(_back, _forward, "назад");

    public void Forward() => Move(_forward, _back, "вперед");

    private void Move(Stack<string> from, Stack<string> to, string action)
    {
        if (!from.TryPop(out string? page))
        {
            Console.WriteLine($"{action}: нікуди");
            return;
        }

        to.Push(_current);
        _current = page;
        Show(action);
    }

    private void Show(string action) => Console.WriteLine($"{action}: {_current}");
}
