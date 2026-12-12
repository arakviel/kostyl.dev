// Та сама частина класу плюс реалізація методу в іншій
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

partial class Importer
{
    partial void OnImported(string description)
    {
        Console.WriteLine($"імпортовано: {description}");
    }
}
