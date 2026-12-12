// CS0108 і CS0109: коли потрібне слово new
Student student = new Student();

class Person
{
    public void Introduce() { }
}

class Student : Person
{
    public void Introduce() { }

    public new void Study() { }
}
