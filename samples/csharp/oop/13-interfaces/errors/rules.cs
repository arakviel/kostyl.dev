// Що компілятор перевіряє в інтерфейсі та його реалізації
interface IPrintable
{
    private int _copies;

    void Print();
}

class Document { }

class Invoice : Document, IPrintable
{
}

class Receipt : Document, IPrintable
{
    void Print() { }
}

class Ticket : IPrintable, Document
{
    public void Print() { }
}

class Label : IPrintable
{
    public int Print() => 1;
}
