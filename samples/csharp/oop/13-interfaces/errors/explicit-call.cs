// Явно реалізований метод не видно через змінну типу класу
Report report = new Report();
report.Save();

interface IFile
{
    void Save();
}

class Report : IFile
{
    void IFile.Save() { }
}
