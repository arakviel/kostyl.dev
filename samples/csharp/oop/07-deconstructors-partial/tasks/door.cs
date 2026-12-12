// Розв'язок «Спробуйте: сигнал дверей»
Door door = new Door();
door.Open();
door.Open();
door.Close();
door.Open();

partial class Door
{
    private bool _isOpen;

    partial void OnOpened(int count);

    private int _count;

    public void Open()
    {
        if (_isOpen)
        {
            return;
        }
        _isOpen = true;
        _count++;
        OnOpened(_count);
    }

    public void Close()
    {
        _isOpen = false;
    }
}

partial class Door
{
    partial void OnOpened(int count)
    {
        Console.WriteLine($"двері відчинено, раз №{count}");
    }
}
