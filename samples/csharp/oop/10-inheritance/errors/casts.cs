// CS0266 і CS0030: перетворення вниз без приведення та між сусідніми класами
Person person = new Student();
Student student = person;

Teacher teacher = new Teacher();
Student other = (Student)teacher;

class Person { }

class Student : Person { }

class Teacher : Person { }
