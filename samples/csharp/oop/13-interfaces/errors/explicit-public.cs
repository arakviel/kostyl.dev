// У явної реалізації немає модифікатора доступу
interface IFile
{
    void Save();
}

class Report : IFile
{
    public void IFile.Save() { }
}
