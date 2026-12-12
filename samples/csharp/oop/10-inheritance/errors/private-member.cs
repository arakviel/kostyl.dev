// CS0122: приватне поле є в об'єкті, але похідний клас його не бачить
Student student = new Student();

class Person
{
    private string _name = "";

    public string Name => _name;
}

class Student : Person
{
    public void Rename(string name) => _name = name;
}
