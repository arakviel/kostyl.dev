// CS0554 і CS0553: перетворення між базовим і похідним класом не перевантажують
Student student = new Student();

class Person
{
    public static explicit operator Person(Student student) => new Person();
}

class Student : Person
{
    public static explicit operator Student(Person person) => new Student();
}
