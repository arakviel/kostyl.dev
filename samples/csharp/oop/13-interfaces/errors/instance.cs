// Об'єкт інтерфейсу створити не можна
IPrintable item = new IPrintable();
item.Print();

interface IPrintable
{
    void Print();
}
