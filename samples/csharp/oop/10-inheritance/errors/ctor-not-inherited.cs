// CS1729: конструктори базового класу не наслідуються
Student student = new Student("Олена");

class Person
{
    public Person() { }

    public Person(string name) { }
}

class Student : Person { }
