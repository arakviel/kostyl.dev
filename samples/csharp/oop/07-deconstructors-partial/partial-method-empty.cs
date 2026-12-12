// Метод без реалізації: виклик зникає разом з обчисленням аргументів
Importer importer = new Importer();
importer.Run();

partial class Importer
{
    private int _calls;

    partial void OnImported(string description);

    public void Run()
    {
        OnImported(Describe());
        Console.WriteLine($"Describe викликано разів: {_calls}");
    }

    private string Describe()
    {
        _calls++;
        return "3 записи";
    }
}
