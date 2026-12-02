// Що компілятор додає до конструктора: початкові значення полів і виклик конструктора Object
Widget widget = new Widget(5);
Console.WriteLine(widget.Describe());

class Empty
{
}

class Widget
{
    private int _a = 1;
    private int _b;

    public Widget(int b)
    {
        _b = b;
    }

    public string Describe()
    {
        return $"_a = {_a}, _b = {_b}";
    }
}
