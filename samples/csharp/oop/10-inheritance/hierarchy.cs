// Ланцюжок базових класів закінчується System.Object
for (Type? type = typeof(GraduateStudent); type is not null; type = type.BaseType)
{
    Console.WriteLine(type.Name);
}

object someone = new GraduateStudent();
Console.WriteLine($"Student: {someone is Student}, Person: {someone is Person}");

class Person { }

class Student : Person { }

class GraduateStudent : Student { }
