// Спершу шукають придатний метод у похідному класі, навіть із перетворенням аргументу
Journal journal = new Journal();
journal.Add(5);
journal.Note(5);

class Log
{
    public void Add(int value) => Console.WriteLine("Log.Add(int)");

    public void Note(int value) => Console.WriteLine("Log.Note(int)");
}

class Journal : Log
{
    public void Add(double value) => Console.WriteLine("Journal.Add(double)");

    public void Note(string text) => Console.WriteLine("Journal.Note(string)");
}
