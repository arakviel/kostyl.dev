// Явна реалізація дає кожному інтерфейсу свій метод з тим самим іменем
Report report = new Report();
IFile file = report;
IDatabase database = report;

file.Save();
database.Save();
report.Print();

interface IFile
{
    void Save();
}

interface IDatabase
{
    void Save();
}

class Report : IFile, IDatabase
{
    void IFile.Save() => Console.WriteLine("збережено у файл");

    void IDatabase.Save() => Console.WriteLine("збережено в базу даних");

    public void Print() => Console.WriteLine("друк звіту");
}
