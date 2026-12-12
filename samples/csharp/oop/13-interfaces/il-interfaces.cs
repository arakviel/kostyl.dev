// Як інтерфейс і його реалізації записані в метаданих
IPrintable item = new Invoice();
item.Print();

interface IPrintable
{
    void Print();
}

interface IFile
{
    void Save();
}

class Invoice : IPrintable, IFile
{
    public void Print() { }

    void IFile.Save() { }
}
