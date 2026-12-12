// Аргумент типу не задовольняє обмеження
var refs = new Refs<int>();
var values = new Values<string>();
var sorted = new Sorted<Plain>();
var factory = new Factory<Person>();
var shelter = new Shelter<string>();

class Refs<T> where T : class
{
}

class Values<T> where T : struct
{
}

class Sorted<T> where T : IComparable<T>
{
}

class Factory<T> where T : new()
{
}

class Shelter<T> where T : Animal
{
}

class Animal
{
}

class Plain
{
}

class Person
{
    public Person(string name)
    {
    }
}
